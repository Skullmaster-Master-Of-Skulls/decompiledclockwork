#!/usr/bin/env python
# -*- coding: utf-8 -*-
"""
Coverage-check script for the Clockwork FeatureMap verification pass (Phase 6).

Extracts, directly from the decompiled first-party C# source:
  1. WCF service-contract operations   (ClockWorkServer.Contracts/.../Contracts/*.cs, [ServiceContract] interfaces)
  2. Public enums and their values     (all first-party folders)
  3. Entity/DTO domain names           (parsed out of FeatureMap/01-domain-inventory.md's two tables)
  4. Web pages / MVC controller actions (ClockWorkWeb/.../user|staff|admin|ctrls|Areas, Controllers/*.cs)

...then checks whether each extracted item's identifier appears anywhere (substring match) in the
concatenated text of FeatureMap/modules/M01..M23*.md, and tallies per-category coverage.

Read-only: this script only reads files under the project root and writes nothing except what the
caller does with its stdout/printed report. Run with: python coverage-check.py > report.txt
(the actual coverage-report.md is hand-assembled from this script's JSON-ish stdout plus narrative).
"""
import os
import re
import sys
import json

ROOT = r"C:\Users\Windows\Desktop\Clockwork Agent Project\ClockworkProject"
FEATUREMAP = os.path.join(ROOT, "FeatureMap")
MODULES_DIR = os.path.join(FEATUREMAP, "modules")

# ---------------------------------------------------------------------------
# First-party folders (extracted from FeatureMap/00-assembly-map.md section 2;
# filtered to those that actually exist as directories on disk).
# ---------------------------------------------------------------------------
FIRST_PARTY_CANDIDATES = """AutoComboBox ClockWorkAPI ClockWorkController ClockWorkLogger ClockWorkModules
ClockWorkServer.Client.CallbackContracts ClockWorkServer.Client.Configuration
ClockWorkServer.Client.Messaging.Core ClockWorkServer.Client.ServiceFactory
ClockWorkServer.Client.Services ClockWorkServer.Common.Services.Impl ClockWorkServer.Contracts
ClockWorkServer.Core ClockWorkServer.Core.Impl ClockWorkWeb ClockWorkWebAPI ClockWorkWebAPIWeb
Common.Barcode Common.ClientManager.ClientCaching Common.ClientManager.Core Common.ClientManager.ICore
Common.ClientManager.Notifications Common.Compression Common.Configuration Common.Converter Common.Core
Common.Core.ApplicationSyncFactories Common.Core.AuthenticationADFS Common.Core.AuthenticationAuthorization
Common.Core.AuthenticationCAS Common.Core.Azure Common.Core.ClockWorkAudit Common.Core.ClockWorkBridge
Common.Core.Exchange Common.Core.FlatFileDataSync Common.Core.Ftp Common.Core.GoogleBooks
Common.Core.GoogleCalendar Common.Core.Jobs Common.Core.Ldap Common.Core.Mappers Common.Core.SpireDoc
Common.Core.UnivDataAccess Common.Core.Updates Common.Core.Web.Deploy Common.DAO Common.DAO.AutoTestBooking
Common.DAO.Azure Common.DAO.Azure.Impl Common.DAO.Entity Common.DAO.Exchange.Impl Common.DAO.FileSign.Impl
Common.DAO.GoogleCalendar.Impl Common.DAO.Helper Common.DAO.Impl Common.DAO.MailBeeEmail
Common.DAO.MergedDocumentPdf Common.DAO.MergedDocumentText Common.DAO.MergedDocumentWord
Common.DAO.Reports.Impl Common.DAO.SFTP.Client Common.DAO.Snapshot Common.DAO.SpireDoc.Impl
Common.DAO.UnivDataAccess.Impl Common.DataFileIO.cs Common.DataStructure Common.DataTables Common.Display
Common.DynamicCompiler Common.Graphics Common.ICore Common.IDisplay Common.Local.ClientManager.Core
Common.Lookup Common.MergedDocumentPdf Common.MergedDocumentText Common.MergedDocumentWord
Common.OracleDatabase Common.Pdf Common.Public Common.Reports.Core Common.Reports.ICore
Common.Reports.Mappers Common.Reports.Public Common.Rest.ClientManager.Core Common.Security
Common.Security.Saml Common.Text Common.TextFormat Common.Threading
Common.UI.ClientManager.UnivAccessThroughServer Common.UI.ClientManager.Web.Auth
Common.UI.ClientManager.Web.Core Common.UI.ClientManager.Web.Core.Impl.Local Common.UI.Web
Common.UI.Web.AccommodationsRequest Common.UI.Web.Appointments Common.UI.Web.ClockWork
Common.UI.Web.DynamicControls Common.UI.Web.DynamicForms Common.UI.Web.Entity Common.UI.Web.Instructors
Common.UI.Web.Interpreters Common.UI.Web.Mappers Common.UI.Web.Notetaking Common.UI.Web.Veterans
Common.Unity Common.WCF Common.Web Common.Web.Deploy Common.Web.Deploy.ClientUpdater
Common.Web.Deploy.ClientUpdater3Service Common.Web.Deploy.ClientUpdaterService Common.Web.Security
Common.WebServices Common.Win32 Common.WinServices Common.Xml Databases DynamicScreens EmailClassLibrary
EncryptionClassLibrary ImportExportClassLibrary ReportFunctions UnivOleDb WCFExtras WCFExtrasPlus
skmValidators""".split()

FIRST_PARTY_FOLDERS = [f for f in FIRST_PARTY_CANDIDATES if os.path.isdir(os.path.join(ROOT, f))]


def iter_cs_files(folders):
    for folder in folders:
        base = os.path.join(ROOT, folder)
        for dirpath, dirnames, filenames in os.walk(base):
            for fn in filenames:
                if fn.endswith(".cs"):
                    yield os.path.join(dirpath, fn)


# ---------------------------------------------------------------------------
# 1. Enums
# ---------------------------------------------------------------------------
ENUM_RE = re.compile(r"\benum\s+(\w+)\s*(?::\s*\w+\s*)?\{(.*?)\}", re.DOTALL)
TOKEN_COMMENT_RE = re.compile(r"//.*")


def extract_enums():
    enums = {}  # name -> (file, [values])
    for path in iter_cs_files(FIRST_PARTY_FOLDERS):
        try:
            with open(path, "r", encoding="utf-8-sig", errors="replace") as fh:
                text = fh.read()
        except OSError:
            continue
        if "enum " not in text:
            continue
        for m in ENUM_RE.finditer(text):
            name, body = m.group(1), m.group(2)
            body_nocomment = TOKEN_COMMENT_RE.sub("", body)
            values = []
            for piece in body_nocomment.split(","):
                piece = piece.strip()
                if not piece:
                    continue
                ident = piece.split("=")[0].strip()
                ident = re.sub(r"[^\w]", "", ident)
                if ident:
                    values.append(ident)
            rel = os.path.relpath(path, ROOT)
            # keep first occurrence; note duplicates are rare partial-class re-decls
            if name not in enums:
                enums[name] = {"file": rel, "values": values}
    return enums


# ---------------------------------------------------------------------------
# 2. WCF service-contract operations
# ---------------------------------------------------------------------------
CONTRACTS_DIR = os.path.join(ROOT, "ClockWorkServer.Contracts", "ClockWorkServer", "Contracts")


def extract_wcf_operations():
    ops = []  # list of dict(interface, method, file)
    if not os.path.isdir(CONTRACTS_DIR):
        return ops
    for fn in sorted(os.listdir(CONTRACTS_DIR)):
        path = os.path.join(CONTRACTS_DIR, fn)
        if not (fn.endswith(".cs") and os.path.isfile(path)):
            continue
        with open(path, "r", encoding="utf-8-sig", errors="replace") as fh:
            text = fh.read()
        if "[ServiceContract" not in text:
            continue
        iface_m = re.search(r"interface\s+(I\w+)", text)
        iface_name = iface_m.group(1) if iface_m else fn[:-3]
        lines = text.splitlines()
        i = 0
        n = len(lines)
        while i < n:
            if "[OperationContract" in lines[i]:
                j = i + 1
                method_name = None
                while j < n and j < i + 12:
                    stripped = lines[j].strip()
                    if stripped.startswith("[") or stripped.startswith("//") or stripped == "":
                        j += 1
                        continue
                    sig_m = re.search(r"\b(\w+)\s*\(", stripped)
                    if sig_m:
                        method_name = sig_m.group(1)
                    break
                if method_name and method_name != iface_name:
                    ops.append({
                        "interface": iface_name,
                        "method": method_name,
                        "file": os.path.relpath(path, ROOT),
                    })
                i = j
            i += 1
    return ops


# ---------------------------------------------------------------------------
# 3. Entity / DTO domains (parsed out of 01-domain-inventory.md)
# ---------------------------------------------------------------------------
def extract_domains():
    path = os.path.join(FEATUREMAP, "01-domain-inventory.md")
    with open(path, "r", encoding="utf-8-sig", errors="replace") as fh:
        lines = fh.readlines()

    entity_domains = []
    dto_domains = []
    section = None
    for line in lines:
        if line.startswith("## 1. Entity domain table"):
            section = "entity"
            continue
        if line.startswith("## 2. DTO domain table"):
            section = "dto"
            continue
        if line.startswith("## 3. Cross-tree correspondence"):
            section = None
            continue
        if section and line.startswith("|"):
            cells = [c.strip() for c in line.strip().strip("|").split("|")]
            if not cells:
                continue
            raw = cells[0].strip()
            # Strip markdown emphasis (**bold**, `code`, *italic*) and any trailing
            # parenthetical/footnote annotation, keep just the leading identifier token.
            raw = re.sub(r"[`*]", "", raw).strip()
            name_m = re.match(r"([A-Za-z0-9_]+)", raw)
            name = name_m.group(1) if name_m else ""
            if name in ("Domain", "") or re.match(r"^-+$", name):
                continue
            if section == "entity":
                entity_domains.append(name)
            else:
                dto_domains.append(name)
    return entity_domains, dto_domains


# ---------------------------------------------------------------------------
# 4. Web pages / controller actions
# ---------------------------------------------------------------------------
WEB_ROOT = os.path.join(ROOT, "ClockWorkWeb", "TechnoPro", "ClockWorkWeb")
PAGE_SUBDIRS = ["user", "staff", "admin", "ctrls", "Areas", "custom"]
CLASS_RE = re.compile(r"\bpublic\s+(?:abstract\s+|sealed\s+|static\s+)*(?:partial\s+)?class\s+(\w+)")
CONTROLLER_METHOD_RE = re.compile(
    r"public\s+(?:virtual\s+|override\s+|async\s+)*[\w<>\[\],\.\s]+?\s(\w+)\s*\([^;{]*\)\s*\{"
)


def extract_web_pages():
    pages = []
    for sub in PAGE_SUBDIRS:
        base = os.path.join(WEB_ROOT, sub)
        if not os.path.isdir(base):
            continue
        for dirpath, dirnames, filenames in os.walk(base):
            # Models/Controllers under an MVC Area are not "pages" (ViewModels and
            # controllers respectively); controllers are extracted separately below.
            dirnames[:] = [d for d in dirnames if d not in ("Models", "Controllers")]
            for fn in filenames:
                if not fn.endswith(".cs"):
                    continue
                path = os.path.join(dirpath, fn)
                with open(path, "r", encoding="utf-8-sig", errors="replace") as fh:
                    text = fh.read()
                m = CLASS_RE.search(text)
                class_name = m.group(1) if m else fn[:-3]
                stem = fn[:-3]
                pages.append({
                    "stem": stem,
                    "class": class_name,
                    "file": os.path.relpath(path, ROOT),
                })
    return pages


def extract_controller_actions():
    actions = []
    # Controllers/*.cs at web root + any */Controllers/*.cs under Areas
    candidates = []
    top_ctrl = os.path.join(WEB_ROOT, "Controllers")
    if os.path.isdir(top_ctrl):
        for fn in os.listdir(top_ctrl):
            if fn.endswith("Controller.cs"):
                candidates.append(os.path.join(top_ctrl, fn))
    areas = os.path.join(WEB_ROOT, "Areas")
    if os.path.isdir(areas):
        for dirpath, dirnames, filenames in os.walk(areas):
            if os.path.basename(dirpath) == "Controllers":
                for fn in filenames:
                    if fn.endswith("Controller.cs"):
                        candidates.append(os.path.join(dirpath, fn))

    skip_methods = {"ToString", "Equals", "GetHashCode", "Dispose", "GetType", "Execute"}
    for path in candidates:
        with open(path, "r", encoding="utf-8-sig", errors="replace") as fh:
            text = fh.read()
        cm = CLASS_RE.search(text)
        class_name = cm.group(1) if cm else os.path.basename(path)[:-3]
        for m in CONTROLLER_METHOD_RE.finditer(text):
            method = m.group(1)
            if method in skip_methods or method == class_name:
                continue
            actions.append({
                "controller": class_name,
                "action": method,
                "file": os.path.relpath(path, ROOT),
            })
    return actions


# ---------------------------------------------------------------------------
# Module-file text (for coverage lookup)
# ---------------------------------------------------------------------------
def load_modules_text():
    per_file = {}
    for fn in sorted(os.listdir(MODULES_DIR)):
        if fn.endswith(".md"):
            with open(os.path.join(MODULES_DIR, fn), "r", encoding="utf-8-sig", errors="replace") as fh:
                per_file[fn] = fh.read()
    combined = "\n".join(per_file.values())
    return combined, per_file


def main():
    combined, per_file = load_modules_text()

    enums = extract_enums()
    ops = extract_wcf_operations()
    entity_domains, dto_domains = extract_domains()
    pages = extract_web_pages()
    actions = extract_controller_actions()

    result = {
        "first_party_folder_count": len(FIRST_PARTY_FOLDERS),
        "enums": {"total": len(enums), "items": enums},
        "wcf_ops": {"total": len(ops), "items": ops},
        "entity_domains": {"total": len(entity_domains), "items": entity_domains},
        "dto_domains": {"total": len(dto_domains), "items": dto_domains},
        "pages": {"total": len(pages), "items": pages},
        "controller_actions": {"total": len(actions), "items": actions},
    }

    def covered(name):
        return name in combined

    # --- Enums: name-level coverage ---
    enum_miss = [n for n in enums if not covered(n)]
    enum_hit = len(enums) - len(enum_miss)

    # --- WCF ops: method-name-level coverage (interface also checked for context) ---
    op_miss = []
    op_hit = 0
    seen_ops = set()
    for op in ops:
        key = (op["interface"], op["method"])
        if key in seen_ops:
            continue
        seen_ops.add(key)
        if covered(op["method"]) or covered(op["interface"] + "." + op["method"]):
            op_hit += 1
        else:
            op_miss.append(op)

    # --- Domains ---
    def domain_coverage(domains):
        miss = [d for d in domains if not covered(d)]
        hit = len(domains) - len(miss)
        return hit, miss

    ent_hit, ent_miss = domain_coverage(entity_domains)
    dto_hit, dto_miss = domain_coverage(dto_domains)

    # --- Pages: stem-level coverage ---
    seen_pages = set()
    page_miss = []
    page_hit = 0
    for p in pages:
        if p["stem"] in seen_pages:
            continue
        seen_pages.add(p["stem"])
        if covered(p["stem"]) or covered(p["class"]):
            page_hit += 1
        else:
            page_miss.append(p)

    # --- Controller actions ---
    seen_actions = set()
    action_miss = []
    action_hit = 0
    for a in actions:
        key = (a["controller"], a["action"])
        if key in seen_actions:
            continue
        seen_actions.add(key)
        if covered(a["action"]) or covered(a["controller"] + "." + a["action"]):
            action_hit += 1
        else:
            action_miss.append(a)

    summary = {
        "enums": {"total": len(enums), "hit": enum_hit, "miss": len(enum_miss)},
        "wcf_ops": {"total": len(seen_ops), "hit": op_hit, "miss": len(op_miss)},
        "entity_domains": {"total": len(entity_domains), "hit": ent_hit, "miss": len(ent_miss)},
        "dto_domains": {"total": len(dto_domains), "hit": dto_hit, "miss": len(dto_miss)},
        "pages": {"total": len(seen_pages), "hit": page_hit, "miss": len(page_miss)},
        "controller_actions": {"total": len(seen_actions), "hit": action_hit, "miss": len(action_miss)},
    }

    out = {
        "summary": summary,
        "misses": {
            "enums": sorted(enum_miss),
            "wcf_ops": [{"interface": o["interface"], "method": o["method"], "file": o["file"]} for o in op_miss],
            "entity_domains": sorted(ent_miss),
            "dto_domains": sorted(dto_miss),
            "pages": [{"stem": p["stem"], "class": p["class"], "file": p["file"]} for p in page_miss],
            "controller_actions": [{"controller": a["controller"], "action": a["action"], "file": a["file"]} for a in action_miss],
        },
        "counts": {
            "first_party_folders_scanned": len(FIRST_PARTY_FOLDERS),
            "total_enums_found": len(enums),
            "total_wcf_ops_found": len(seen_ops),
            "total_wcf_interfaces_found": len(set(o["interface"] for o in ops)),
            "total_entity_domains": len(entity_domains),
            "total_dto_domains": len(dto_domains),
            "total_pages_found": len(seen_pages),
            "total_controller_actions_found": len(seen_actions),
        },
    }
    print(json.dumps(out, indent=2))


if __name__ == "__main__":
    main()

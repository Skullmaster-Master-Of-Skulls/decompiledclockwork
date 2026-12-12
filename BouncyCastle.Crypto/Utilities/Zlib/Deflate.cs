using System;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x0200063D RID: 1597
	public sealed class Deflate
	{
		// Token: 0x06003224 RID: 12836 RVA: 0x0010DB5C File Offset: 0x0010CB5C
		static Deflate()
		{
			Deflate.config_table[0] = new Deflate.Config(0, 0, 0, 0, 0);
			Deflate.config_table[1] = new Deflate.Config(4, 4, 8, 4, 1);
			Deflate.config_table[2] = new Deflate.Config(4, 5, 16, 8, 1);
			Deflate.config_table[3] = new Deflate.Config(4, 6, 32, 32, 1);
			Deflate.config_table[4] = new Deflate.Config(4, 4, 16, 16, 2);
			Deflate.config_table[5] = new Deflate.Config(8, 16, 32, 32, 2);
			Deflate.config_table[6] = new Deflate.Config(8, 16, 128, 128, 2);
			Deflate.config_table[7] = new Deflate.Config(8, 32, 128, 256, 2);
			Deflate.config_table[8] = new Deflate.Config(32, 128, 258, 1024, 2);
			Deflate.config_table[9] = new Deflate.Config(32, 258, 258, 4096, 2);
		}

		// Token: 0x06003225 RID: 12837 RVA: 0x0010DCB4 File Offset: 0x0010CCB4
		internal Deflate()
		{
			this.dyn_ltree = new short[1146];
			this.dyn_dtree = new short[122];
			this.bl_tree = new short[78];
		}

		// Token: 0x06003226 RID: 12838 RVA: 0x0010DD40 File Offset: 0x0010CD40
		internal void lm_init()
		{
			this.window_size = 2 * this.w_size;
			this.head[this.hash_size - 1] = 0;
			for (int i = 0; i < this.hash_size - 1; i++)
			{
				this.head[i] = 0;
			}
			this.max_lazy_match = Deflate.config_table[this.level].max_lazy;
			this.good_match = Deflate.config_table[this.level].good_length;
			this.nice_match = Deflate.config_table[this.level].nice_length;
			this.max_chain_length = Deflate.config_table[this.level].max_chain;
			this.strstart = 0;
			this.block_start = 0;
			this.lookahead = 0;
			this.match_length = (this.prev_length = 2);
			this.match_available = 0;
			this.ins_h = 0;
		}

		// Token: 0x06003227 RID: 12839 RVA: 0x0010DE18 File Offset: 0x0010CE18
		internal void tr_init()
		{
			this.l_desc.dyn_tree = this.dyn_ltree;
			this.l_desc.stat_desc = StaticTree.static_l_desc;
			this.d_desc.dyn_tree = this.dyn_dtree;
			this.d_desc.stat_desc = StaticTree.static_d_desc;
			this.bl_desc.dyn_tree = this.bl_tree;
			this.bl_desc.stat_desc = StaticTree.static_bl_desc;
			this.bi_buf = 0U;
			this.bi_valid = 0;
			this.last_eob_len = 8;
			this.init_block();
		}

		// Token: 0x06003228 RID: 12840 RVA: 0x0010DEA4 File Offset: 0x0010CEA4
		internal void init_block()
		{
			for (int i = 0; i < 286; i++)
			{
				this.dyn_ltree[i * 2] = 0;
			}
			for (int j = 0; j < 30; j++)
			{
				this.dyn_dtree[j * 2] = 0;
			}
			for (int k = 0; k < 19; k++)
			{
				this.bl_tree[k * 2] = 0;
			}
			this.dyn_ltree[512] = 1;
			this.opt_len = (this.static_len = 0);
			this.last_lit = (this.matches = 0);
		}

		// Token: 0x06003229 RID: 12841 RVA: 0x0010DF2C File Offset: 0x0010CF2C
		internal void pqdownheap(short[] tree, int k)
		{
			int num = this.heap[k];
			for (int i = k << 1; i <= this.heap_len; i <<= 1)
			{
				if (i < this.heap_len && Deflate.smaller(tree, this.heap[i + 1], this.heap[i], this.depth))
				{
					i++;
				}
				if (Deflate.smaller(tree, num, this.heap[i], this.depth))
				{
					break;
				}
				this.heap[k] = this.heap[i];
				k = i;
			}
			this.heap[k] = num;
		}

		// Token: 0x0600322A RID: 12842 RVA: 0x0010DFB8 File Offset: 0x0010CFB8
		internal static bool smaller(short[] tree, int n, int m, byte[] depth)
		{
			short num = tree[n * 2];
			short num2 = tree[m * 2];
			return num < num2 || (num == num2 && depth[n] <= depth[m]);
		}

		// Token: 0x0600322B RID: 12843 RVA: 0x0010DFE8 File Offset: 0x0010CFE8
		internal void scan_tree(short[] tree, int max_code)
		{
			int num = -1;
			int num2 = (int)tree[1];
			int num3 = 0;
			int num4 = 7;
			int num5 = 4;
			if (num2 == 0)
			{
				num4 = 138;
				num5 = 3;
			}
			tree[(max_code + 1) * 2 + 1] = -1;
			for (int i = 0; i <= max_code; i++)
			{
				int num6 = num2;
				num2 = (int)tree[(i + 1) * 2 + 1];
				if (++num3 >= num4 || num6 != num2)
				{
					if (num3 < num5)
					{
						short[] array;
						IntPtr intPtr;
						(array = this.bl_tree)[(int)(intPtr = (IntPtr)(num6 * 2))] = array[(int)intPtr] + (short)num3;
					}
					else if (num6 != 0)
					{
						short[] array;
						if (num6 != num)
						{
							IntPtr intPtr;
							(array = this.bl_tree)[(int)(intPtr = (IntPtr)(num6 * 2))] = array[(int)intPtr] + 1;
						}
						(array = this.bl_tree)[32] = array[32] + 1;
					}
					else if (num3 <= 10)
					{
						short[] array;
						(array = this.bl_tree)[34] = array[34] + 1;
					}
					else
					{
						short[] array;
						(array = this.bl_tree)[36] = array[36] + 1;
					}
					num3 = 0;
					num = num6;
					if (num2 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else if (num6 == num2)
					{
						num4 = 6;
						num5 = 3;
					}
					else
					{
						num4 = 7;
						num5 = 4;
					}
				}
			}
		}

		// Token: 0x0600322C RID: 12844 RVA: 0x0010E0F8 File Offset: 0x0010D0F8
		internal int build_bl_tree()
		{
			this.scan_tree(this.dyn_ltree, this.l_desc.max_code);
			this.scan_tree(this.dyn_dtree, this.d_desc.max_code);
			this.bl_desc.build_tree(this);
			int num = 18;
			while (num >= 3 && this.bl_tree[(int)(Tree.bl_order[num] * 2 + 1)] == 0)
			{
				num--;
			}
			this.opt_len += 3 * (num + 1) + 5 + 5 + 4;
			return num;
		}

		// Token: 0x0600322D RID: 12845 RVA: 0x0010E17C File Offset: 0x0010D17C
		internal void send_all_trees(int lcodes, int dcodes, int blcodes)
		{
			this.send_bits(lcodes - 257, 5);
			this.send_bits(dcodes - 1, 5);
			this.send_bits(blcodes - 4, 4);
			for (int i = 0; i < blcodes; i++)
			{
				this.send_bits((int)this.bl_tree[(int)(Tree.bl_order[i] * 2 + 1)], 3);
			}
			this.send_tree(this.dyn_ltree, lcodes - 1);
			this.send_tree(this.dyn_dtree, dcodes - 1);
		}

		// Token: 0x0600322E RID: 12846 RVA: 0x0010E1F0 File Offset: 0x0010D1F0
		internal void send_tree(short[] tree, int max_code)
		{
			int num = -1;
			int num2 = (int)tree[1];
			int num3 = 0;
			int num4 = 7;
			int num5 = 4;
			if (num2 == 0)
			{
				num4 = 138;
				num5 = 3;
			}
			for (int i = 0; i <= max_code; i++)
			{
				int num6 = num2;
				num2 = (int)tree[(i + 1) * 2 + 1];
				if (++num3 >= num4 || num6 != num2)
				{
					if (num3 < num5)
					{
						do
						{
							this.send_code(num6, this.bl_tree);
						}
						while (--num3 != 0);
					}
					else if (num6 != 0)
					{
						if (num6 != num)
						{
							this.send_code(num6, this.bl_tree);
							num3--;
						}
						this.send_code(16, this.bl_tree);
						this.send_bits(num3 - 3, 2);
					}
					else if (num3 <= 10)
					{
						this.send_code(17, this.bl_tree);
						this.send_bits(num3 - 3, 3);
					}
					else
					{
						this.send_code(18, this.bl_tree);
						this.send_bits(num3 - 11, 7);
					}
					num3 = 0;
					num = num6;
					if (num2 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else if (num6 == num2)
					{
						num4 = 6;
						num5 = 3;
					}
					else
					{
						num4 = 7;
						num5 = 4;
					}
				}
			}
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x0010E300 File Offset: 0x0010D300
		internal void put_byte(byte[] p, int start, int len)
		{
			Array.Copy(p, start, this.pending_buf, this.pending, len);
			this.pending += len;
		}

		// Token: 0x06003230 RID: 12848 RVA: 0x0010E330 File Offset: 0x0010D330
		internal void put_byte(byte c)
		{
			this.pending_buf[this.pending++] = c;
		}

		// Token: 0x06003231 RID: 12849 RVA: 0x0010E358 File Offset: 0x0010D358
		internal void put_short(int w)
		{
			this.pending_buf[this.pending++] = (byte)w;
			this.pending_buf[this.pending++] = (byte)(w >> 8);
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x0010E39C File Offset: 0x0010D39C
		internal void putShortMSB(int b)
		{
			this.pending_buf[this.pending++] = (byte)(b >> 8);
			this.pending_buf[this.pending++] = (byte)b;
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x0010E3E0 File Offset: 0x0010D3E0
		internal void send_code(int c, short[] tree)
		{
			int num = c * 2;
			this.send_bits((int)tree[num] & 65535, (int)tree[num + 1] & 65535);
		}

		// Token: 0x06003234 RID: 12852 RVA: 0x0010E40C File Offset: 0x0010D40C
		internal void send_bits(int val, int length)
		{
			if (this.bi_valid > 16 - length)
			{
				this.bi_buf |= (uint)((uint)val << this.bi_valid);
				this.pending_buf[this.pending++] = (byte)this.bi_buf;
				this.pending_buf[this.pending++] = (byte)(this.bi_buf >> 8);
				this.bi_buf = (uint)val >> 16 - this.bi_valid;
				this.bi_valid += length - 16;
				return;
			}
			this.bi_buf |= (uint)((uint)val << this.bi_valid);
			this.bi_valid += length;
		}

		// Token: 0x06003235 RID: 12853 RVA: 0x0010E4CC File Offset: 0x0010D4CC
		internal void _tr_align()
		{
			this.send_bits(2, 3);
			this.send_code(256, StaticTree.static_ltree);
			this.bi_flush();
			if (1 + this.last_eob_len + 10 - this.bi_valid < 9)
			{
				this.send_bits(2, 3);
				this.send_code(256, StaticTree.static_ltree);
				this.bi_flush();
			}
			this.last_eob_len = 7;
		}

		// Token: 0x06003236 RID: 12854 RVA: 0x0010E534 File Offset: 0x0010D534
		internal bool _tr_tally(int dist, int lc)
		{
			this.pending_buf[this.d_buf + this.last_lit * 2] = (byte)(dist >> 8);
			this.pending_buf[this.d_buf + this.last_lit * 2 + 1] = (byte)dist;
			this.pending_buf[this.l_buf + this.last_lit] = (byte)lc;
			this.last_lit++;
			if (dist == 0)
			{
				short[] array;
				IntPtr intPtr;
				(array = this.dyn_ltree)[(int)(intPtr = (IntPtr)(lc * 2))] = array[(int)intPtr] + 1;
			}
			else
			{
				this.matches++;
				dist--;
				short[] array;
				IntPtr intPtr;
				(array = this.dyn_ltree)[(int)(intPtr = ((IntPtr)Tree._length_code[lc] + 256 + 1) * 2)] = array[(int)intPtr] + 1;
				(array = this.dyn_dtree)[(int)(intPtr = (IntPtr)(Tree.d_code(dist) * 2))] = array[(int)intPtr] + 1;
			}
			if ((this.last_lit & 8191) == 0 && this.level > 2)
			{
				int num = this.last_lit * 8;
				int num2 = this.strstart - this.block_start;
				for (int i = 0; i < 30; i++)
				{
					num += (int)((long)this.dyn_dtree[i * 2] * (5L + (long)Tree.extra_dbits[i]));
				}
				num >>= 3;
				if (this.matches < this.last_lit / 2 && num < num2 / 2)
				{
					return true;
				}
			}
			return this.last_lit == this.lit_bufsize - 1;
		}

		// Token: 0x06003237 RID: 12855 RVA: 0x0010E688 File Offset: 0x0010D688
		internal void compress_block(short[] ltree, short[] dtree)
		{
			int num = 0;
			if (this.last_lit != 0)
			{
				do
				{
					int num2 = (((int)this.pending_buf[this.d_buf + num * 2] << 8) & 65280) | (int)(this.pending_buf[this.d_buf + num * 2 + 1] & byte.MaxValue);
					int num3 = (int)(this.pending_buf[this.l_buf + num] & byte.MaxValue);
					num++;
					if (num2 == 0)
					{
						this.send_code(num3, ltree);
					}
					else
					{
						int num4 = (int)Tree._length_code[num3];
						this.send_code(num4 + 256 + 1, ltree);
						int num5 = Tree.extra_lbits[num4];
						if (num5 != 0)
						{
							num3 -= Tree.base_length[num4];
							this.send_bits(num3, num5);
						}
						num2--;
						num4 = Tree.d_code(num2);
						this.send_code(num4, dtree);
						num5 = Tree.extra_dbits[num4];
						if (num5 != 0)
						{
							num2 -= Tree.base_dist[num4];
							this.send_bits(num2, num5);
						}
					}
				}
				while (num < this.last_lit);
			}
			this.send_code(256, ltree);
			this.last_eob_len = (int)ltree[513];
		}

		// Token: 0x06003238 RID: 12856 RVA: 0x0010E790 File Offset: 0x0010D790
		internal void set_data_type()
		{
			int i = 0;
			int num = 0;
			int num2 = 0;
			while (i < 7)
			{
				num2 += (int)this.dyn_ltree[i * 2];
				i++;
			}
			while (i < 128)
			{
				num += (int)this.dyn_ltree[i * 2];
				i++;
			}
			while (i < 256)
			{
				num2 += (int)this.dyn_ltree[i * 2];
				i++;
			}
			this.data_type = ((num2 > num >> 2) ? 0 : 1);
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x0010E804 File Offset: 0x0010D804
		internal void bi_flush()
		{
			if (this.bi_valid == 16)
			{
				this.pending_buf[this.pending++] = (byte)this.bi_buf;
				this.pending_buf[this.pending++] = (byte)(this.bi_buf >> 8);
				this.bi_buf = 0U;
				this.bi_valid = 0;
				return;
			}
			if (this.bi_valid >= 8)
			{
				this.pending_buf[this.pending++] = (byte)this.bi_buf;
				this.bi_buf >>= 8;
				this.bi_buf &= 255U;
				this.bi_valid -= 8;
			}
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x0010E8C0 File Offset: 0x0010D8C0
		internal void bi_windup()
		{
			if (this.bi_valid > 8)
			{
				this.pending_buf[this.pending++] = (byte)this.bi_buf;
				this.pending_buf[this.pending++] = (byte)(this.bi_buf >> 8);
			}
			else if (this.bi_valid > 0)
			{
				this.pending_buf[this.pending++] = (byte)this.bi_buf;
			}
			this.bi_buf = 0U;
			this.bi_valid = 0;
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x0010E950 File Offset: 0x0010D950
		internal void copy_block(int buf, int len, bool header)
		{
			this.bi_windup();
			this.last_eob_len = 8;
			if (header)
			{
				this.put_short((int)((short)len));
				this.put_short((int)((short)(~(short)len)));
			}
			this.put_byte(this.window, buf, len);
		}

		// Token: 0x0600323C RID: 12860 RVA: 0x0010E98C File Offset: 0x0010D98C
		internal void flush_block_only(bool eof)
		{
			this._tr_flush_block((this.block_start >= 0) ? this.block_start : (-1), this.strstart - this.block_start, eof);
			this.block_start = this.strstart;
			this.strm.flush_pending();
		}

		// Token: 0x0600323D RID: 12861 RVA: 0x0010E9D8 File Offset: 0x0010D9D8
		internal int deflate_stored(int flush)
		{
			int num = 65535;
			if (num > this.pending_buf_size - 5)
			{
				num = this.pending_buf_size - 5;
			}
			for (;;)
			{
				if (this.lookahead <= 1)
				{
					this.fill_window();
					if (this.lookahead == 0 && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto IL_00D7;
					}
				}
				this.strstart += this.lookahead;
				this.lookahead = 0;
				int num2 = this.block_start + num;
				if (this.strstart == 0 || this.strstart >= num2)
				{
					this.lookahead = this.strstart - num2;
					this.strstart = num2;
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
				if (this.strstart - this.block_start >= this.w_size - 262)
				{
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			IL_00D7:
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out == 0)
			{
				if (flush != 4)
				{
					return 0;
				}
				return 2;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x0600323E RID: 12862 RVA: 0x0010EAE4 File Offset: 0x0010DAE4
		internal void _tr_stored_block(int buf, int stored_len, bool eof)
		{
			this.send_bits(eof ? 1 : 0, 3);
			this.copy_block(buf, stored_len, true);
		}

		// Token: 0x0600323F RID: 12863 RVA: 0x0010EB08 File Offset: 0x0010DB08
		internal void _tr_flush_block(int buf, int stored_len, bool eof)
		{
			int num = 0;
			int num2;
			int num3;
			if (this.level > 0)
			{
				if (this.data_type == 2)
				{
					this.set_data_type();
				}
				this.l_desc.build_tree(this);
				this.d_desc.build_tree(this);
				num = this.build_bl_tree();
				num2 = this.opt_len + 3 + 7 >> 3;
				num3 = this.static_len + 3 + 7 >> 3;
				if (num3 <= num2)
				{
					num2 = num3;
				}
			}
			else
			{
				num3 = (num2 = stored_len + 5);
			}
			if (stored_len + 4 <= num2 && buf != -1)
			{
				this._tr_stored_block(buf, stored_len, eof);
			}
			else if (num3 == num2)
			{
				this.send_bits(2 + (eof ? 1 : 0), 3);
				this.compress_block(StaticTree.static_ltree, StaticTree.static_dtree);
			}
			else
			{
				this.send_bits(4 + (eof ? 1 : 0), 3);
				this.send_all_trees(this.l_desc.max_code + 1, this.d_desc.max_code + 1, num + 1);
				this.compress_block(this.dyn_ltree, this.dyn_dtree);
			}
			this.init_block();
			if (eof)
			{
				this.bi_windup();
			}
		}

		// Token: 0x06003240 RID: 12864 RVA: 0x0010EC08 File Offset: 0x0010DC08
		internal void fill_window()
		{
			for (;;)
			{
				int num = this.window_size - this.lookahead - this.strstart;
				int num2;
				if (num == 0 && this.strstart == 0 && this.lookahead == 0)
				{
					num = this.w_size;
				}
				else if (num == -1)
				{
					num--;
				}
				else if (this.strstart >= this.w_size + this.w_size - 262)
				{
					Array.Copy(this.window, this.w_size, this.window, 0, this.w_size);
					this.match_start -= this.w_size;
					this.strstart -= this.w_size;
					this.block_start -= this.w_size;
					num2 = this.hash_size;
					int num3 = num2;
					do
					{
						int num4 = (int)this.head[--num3] & 65535;
						this.head[num3] = (short)((num4 >= this.w_size) ? (num4 - this.w_size) : 0);
					}
					while (--num2 != 0);
					num2 = this.w_size;
					num3 = num2;
					do
					{
						int num4 = (int)this.prev[--num3] & 65535;
						this.prev[num3] = (short)((num4 >= this.w_size) ? (num4 - this.w_size) : 0);
					}
					while (--num2 != 0);
					num += this.w_size;
				}
				if (this.strm.avail_in == 0)
				{
					break;
				}
				num2 = this.strm.read_buf(this.window, this.strstart + this.lookahead, num);
				this.lookahead += num2;
				if (this.lookahead >= 3)
				{
					this.ins_h = (int)(this.window[this.strstart] & byte.MaxValue);
					this.ins_h = ((this.ins_h << this.hash_shift) ^ (int)(this.window[this.strstart + 1] & byte.MaxValue)) & this.hash_mask;
				}
				if (this.lookahead >= 262 || this.strm.avail_in == 0)
				{
					return;
				}
			}
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x0010EE04 File Offset: 0x0010DE04
		internal int deflate_fast(int flush)
		{
			int num = 0;
			for (;;)
			{
				if (this.lookahead < 262)
				{
					this.fill_window();
					if (this.lookahead < 262 && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto IL_02C6;
					}
				}
				if (this.lookahead >= 3)
				{
					this.ins_h = ((this.ins_h << this.hash_shift) ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask;
					num = (int)this.head[this.ins_h] & 65535;
					this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
					this.head[this.ins_h] = (short)this.strstart;
				}
				if ((long)num != 0L && ((this.strstart - num) & 65535) <= this.w_size - 262 && this.strategy != 2)
				{
					this.match_length = this.longest_match(num);
				}
				bool flag;
				if (this.match_length >= 3)
				{
					flag = this._tr_tally(this.strstart - this.match_start, this.match_length - 3);
					this.lookahead -= this.match_length;
					if (this.match_length <= this.max_lazy_match && this.lookahead >= 3)
					{
						this.match_length--;
						do
						{
							this.strstart++;
							this.ins_h = ((this.ins_h << this.hash_shift) ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask;
							num = (int)this.head[this.ins_h] & 65535;
							this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
							this.head[this.ins_h] = (short)this.strstart;
						}
						while (--this.match_length != 0);
						this.strstart++;
					}
					else
					{
						this.strstart += this.match_length;
						this.match_length = 0;
						this.ins_h = (int)(this.window[this.strstart] & byte.MaxValue);
						this.ins_h = ((this.ins_h << this.hash_shift) ^ (int)(this.window[this.strstart + 1] & byte.MaxValue)) & this.hash_mask;
					}
				}
				else
				{
					flag = this._tr_tally(0, (int)(this.window[this.strstart] & byte.MaxValue));
					this.lookahead--;
					this.strstart++;
				}
				if (flag)
				{
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			IL_02C6:
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out == 0)
			{
				if (flush == 4)
				{
					return 2;
				}
				return 0;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x0010F100 File Offset: 0x0010E100
		internal int deflate_slow(int flush)
		{
			int num = 0;
			for (;;)
			{
				if (this.lookahead < 262)
				{
					this.fill_window();
					if (this.lookahead < 262 && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto IL_0323;
					}
				}
				if (this.lookahead >= 3)
				{
					this.ins_h = ((this.ins_h << this.hash_shift) ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask;
					num = (int)this.head[this.ins_h] & 65535;
					this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
					this.head[this.ins_h] = (short)this.strstart;
				}
				this.prev_length = this.match_length;
				this.prev_match = this.match_start;
				this.match_length = 2;
				if (num != 0 && this.prev_length < this.max_lazy_match && ((this.strstart - num) & 65535) <= this.w_size - 262)
				{
					if (this.strategy != 2)
					{
						this.match_length = this.longest_match(num);
					}
					if (this.match_length <= 5 && (this.strategy == 1 || (this.match_length == 3 && this.strstart - this.match_start > 4096)))
					{
						this.match_length = 2;
					}
				}
				if (this.prev_length >= 3 && this.match_length <= this.prev_length)
				{
					int num2 = this.strstart + this.lookahead - 3;
					bool flag = this._tr_tally(this.strstart - 1 - this.prev_match, this.prev_length - 3);
					this.lookahead -= this.prev_length - 1;
					this.prev_length -= 2;
					do
					{
						if (++this.strstart <= num2)
						{
							this.ins_h = ((this.ins_h << this.hash_shift) ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask;
							num = (int)this.head[this.ins_h] & 65535;
							this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
							this.head[this.ins_h] = (short)this.strstart;
						}
					}
					while (--this.prev_length != 0);
					this.match_available = 0;
					this.match_length = 2;
					this.strstart++;
					if (flag)
					{
						this.flush_block_only(false);
						if (this.strm.avail_out == 0)
						{
							return 0;
						}
					}
				}
				else if (this.match_available != 0)
				{
					bool flag = this._tr_tally(0, (int)(this.window[this.strstart - 1] & byte.MaxValue));
					if (flag)
					{
						this.flush_block_only(false);
					}
					this.strstart++;
					this.lookahead--;
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
				else
				{
					this.match_available = 1;
					this.strstart++;
					this.lookahead--;
				}
			}
			return 0;
			IL_0323:
			if (this.match_available != 0)
			{
				bool flag = this._tr_tally(0, (int)(this.window[this.strstart - 1] & byte.MaxValue));
				this.match_available = 0;
			}
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out == 0)
			{
				if (flush == 4)
				{
					return 2;
				}
				return 0;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x06003243 RID: 12867 RVA: 0x0010F484 File Offset: 0x0010E484
		internal int longest_match(int cur_match)
		{
			int num = this.max_chain_length;
			int num2 = this.strstart;
			int num3 = this.prev_length;
			int num4 = ((this.strstart > this.w_size - 262) ? (this.strstart - (this.w_size - 262)) : 0);
			int num5 = this.nice_match;
			int num6 = this.w_mask;
			int num7 = this.strstart + 258;
			byte b = this.window[num2 + num3 - 1];
			byte b2 = this.window[num2 + num3];
			if (this.prev_length >= this.good_match)
			{
				num >>= 2;
			}
			if (num5 > this.lookahead)
			{
				num5 = this.lookahead;
			}
			do
			{
				int num8 = cur_match;
				if (this.window[num8 + num3] == b2 && this.window[num8 + num3 - 1] == b && this.window[num8] == this.window[num2] && this.window[++num8] == this.window[num2 + 1])
				{
					num2 += 2;
					num8++;
					while (this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && num2 < num7)
					{
					}
					int num9 = 258 - (num7 - num2);
					num2 = num7 - 258;
					if (num9 > num3)
					{
						this.match_start = cur_match;
						num3 = num9;
						if (num9 >= num5)
						{
							break;
						}
						b = this.window[num2 + num3 - 1];
						b2 = this.window[num2 + num3];
					}
				}
			}
			while ((cur_match = (int)this.prev[cur_match & num6] & 65535) > num4 && --num != 0);
			if (num3 <= this.lookahead)
			{
				return num3;
			}
			return this.lookahead;
		}

		// Token: 0x06003244 RID: 12868 RVA: 0x0010F6EC File Offset: 0x0010E6EC
		internal int deflateInit(ZStream strm, int level, int bits)
		{
			return this.deflateInit2(strm, level, 8, bits, 8, 0);
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x0010F708 File Offset: 0x0010E708
		internal int deflateInit(ZStream strm, int level)
		{
			return this.deflateInit(strm, level, 15);
		}

		// Token: 0x06003246 RID: 12870 RVA: 0x0010F720 File Offset: 0x0010E720
		internal int deflateInit2(ZStream strm, int level, int method, int windowBits, int memLevel, int strategy)
		{
			int num = 0;
			strm.msg = null;
			if (level == -1)
			{
				level = 6;
			}
			if (windowBits < 0)
			{
				num = 1;
				windowBits = -windowBits;
			}
			if (memLevel < 1 || memLevel > 9 || method != 8 || windowBits < 9 || windowBits > 15 || level < 0 || level > 9 || strategy < 0 || strategy > 2)
			{
				return -2;
			}
			strm.dstate = this;
			this.noheader = num;
			this.w_bits = windowBits;
			this.w_size = 1 << this.w_bits;
			this.w_mask = this.w_size - 1;
			this.hash_bits = memLevel + 7;
			this.hash_size = 1 << this.hash_bits;
			this.hash_mask = this.hash_size - 1;
			this.hash_shift = (this.hash_bits + 3 - 1) / 3;
			this.window = new byte[this.w_size * 2];
			this.prev = new short[this.w_size];
			this.head = new short[this.hash_size];
			this.lit_bufsize = 1 << memLevel + 6;
			this.pending_buf = new byte[this.lit_bufsize * 4];
			this.pending_buf_size = this.lit_bufsize * 4;
			this.d_buf = this.lit_bufsize / 2;
			this.l_buf = 3 * this.lit_bufsize;
			this.level = level;
			this.strategy = strategy;
			this.method = (byte)method;
			return this.deflateReset(strm);
		}

		// Token: 0x06003247 RID: 12871 RVA: 0x0010F88C File Offset: 0x0010E88C
		internal int deflateReset(ZStream strm)
		{
			strm.total_in = (strm.total_out = 0L);
			strm.msg = null;
			strm.data_type = 2;
			this.pending = 0;
			this.pending_out = 0;
			if (this.noheader < 0)
			{
				this.noheader = 0;
			}
			this.status = ((this.noheader != 0) ? 113 : 42);
			strm.adler = strm._adler.adler32(0L, null, 0, 0);
			this.last_flush = 0;
			this.tr_init();
			this.lm_init();
			return 0;
		}

		// Token: 0x06003248 RID: 12872 RVA: 0x0010F914 File Offset: 0x0010E914
		internal int deflateEnd()
		{
			if (this.status != 42 && this.status != 113 && this.status != 666)
			{
				return -2;
			}
			this.pending_buf = null;
			this.head = null;
			this.prev = null;
			this.window = null;
			if (this.status != 113)
			{
				return 0;
			}
			return -3;
		}

		// Token: 0x06003249 RID: 12873 RVA: 0x0010F970 File Offset: 0x0010E970
		internal int deflateParams(ZStream strm, int _level, int _strategy)
		{
			int num = 0;
			if (_level == -1)
			{
				_level = 6;
			}
			if (_level < 0 || _level > 9 || _strategy < 0 || _strategy > 2)
			{
				return -2;
			}
			if (Deflate.config_table[this.level].func != Deflate.config_table[_level].func && strm.total_in != 0L)
			{
				num = strm.deflate(1);
			}
			if (this.level != _level)
			{
				this.level = _level;
				this.max_lazy_match = Deflate.config_table[this.level].max_lazy;
				this.good_match = Deflate.config_table[this.level].good_length;
				this.nice_match = Deflate.config_table[this.level].nice_length;
				this.max_chain_length = Deflate.config_table[this.level].max_chain;
			}
			this.strategy = _strategy;
			return num;
		}

		// Token: 0x0600324A RID: 12874 RVA: 0x0010FA40 File Offset: 0x0010EA40
		internal int deflateSetDictionary(ZStream strm, byte[] dictionary, int dictLength)
		{
			int num = dictLength;
			int num2 = 0;
			if (dictionary == null || this.status != 42)
			{
				return -2;
			}
			strm.adler = strm._adler.adler32(strm.adler, dictionary, 0, dictLength);
			if (num < 3)
			{
				return 0;
			}
			if (num > this.w_size - 262)
			{
				num = this.w_size - 262;
				num2 = dictLength - num;
			}
			Array.Copy(dictionary, num2, this.window, 0, num);
			this.strstart = num;
			this.block_start = num;
			this.ins_h = (int)(this.window[0] & byte.MaxValue);
			this.ins_h = ((this.ins_h << this.hash_shift) ^ (int)(this.window[1] & byte.MaxValue)) & this.hash_mask;
			for (int i = 0; i <= num - 3; i++)
			{
				this.ins_h = ((this.ins_h << this.hash_shift) ^ (int)(this.window[i + 2] & byte.MaxValue)) & this.hash_mask;
				this.prev[i & this.w_mask] = this.head[this.ins_h];
				this.head[this.ins_h] = (short)i;
			}
			return 0;
		}

		// Token: 0x0600324B RID: 12875 RVA: 0x0010FB68 File Offset: 0x0010EB68
		internal int deflate(ZStream strm, int flush)
		{
			if (flush > 4 || flush < 0)
			{
				return -2;
			}
			if (strm.next_out == null || (strm.next_in == null && strm.avail_in != 0) || (this.status == 666 && flush != 4))
			{
				strm.msg = Deflate.z_errmsg[4];
				return -2;
			}
			if (strm.avail_out == 0)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			this.strm = strm;
			int num = this.last_flush;
			this.last_flush = flush;
			if (this.status == 42)
			{
				int num2 = 8 + (this.w_bits - 8 << 4) << 8;
				int num3 = ((this.level - 1) & 255) >> 1;
				if (num3 > 3)
				{
					num3 = 3;
				}
				num2 |= num3 << 6;
				if (this.strstart != 0)
				{
					num2 |= 32;
				}
				num2 += 31 - num2 % 31;
				this.status = 113;
				this.putShortMSB(num2);
				if (this.strstart != 0)
				{
					this.putShortMSB((int)(strm.adler >> 16));
					this.putShortMSB((int)(strm.adler & 65535L));
				}
				strm.adler = strm._adler.adler32(0L, null, 0, 0);
			}
			if (this.pending != 0)
			{
				strm.flush_pending();
				if (strm.avail_out == 0)
				{
					this.last_flush = -1;
					return 0;
				}
			}
			else if (strm.avail_in == 0 && flush <= num && flush != 4)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			if (this.status == 666 && strm.avail_in != 0)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			if (strm.avail_in != 0 || this.lookahead != 0 || (flush != 0 && this.status != 666))
			{
				int num4 = -1;
				switch (Deflate.config_table[this.level].func)
				{
				case 0:
					num4 = this.deflate_stored(flush);
					break;
				case 1:
					num4 = this.deflate_fast(flush);
					break;
				case 2:
					num4 = this.deflate_slow(flush);
					break;
				}
				if (num4 == 2 || num4 == 3)
				{
					this.status = 666;
				}
				if (num4 == 0 || num4 == 2)
				{
					if (strm.avail_out == 0)
					{
						this.last_flush = -1;
					}
					return 0;
				}
				if (num4 == 1)
				{
					if (flush == 1)
					{
						this._tr_align();
					}
					else
					{
						this._tr_stored_block(0, 0, false);
						if (flush == 3)
						{
							for (int i = 0; i < this.hash_size; i++)
							{
								this.head[i] = 0;
							}
						}
					}
					strm.flush_pending();
					if (strm.avail_out == 0)
					{
						this.last_flush = -1;
						return 0;
					}
				}
			}
			if (flush != 4)
			{
				return 0;
			}
			if (this.noheader != 0)
			{
				return 1;
			}
			this.putShortMSB((int)(strm.adler >> 16));
			this.putShortMSB((int)(strm.adler & 65535L));
			strm.flush_pending();
			this.noheader = -1;
			if (this.pending == 0)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04001854 RID: 6228
		private const int MAX_MEM_LEVEL = 9;

		// Token: 0x04001855 RID: 6229
		private const int Z_DEFAULT_COMPRESSION = -1;

		// Token: 0x04001856 RID: 6230
		private const int MAX_WBITS = 15;

		// Token: 0x04001857 RID: 6231
		private const int DEF_MEM_LEVEL = 8;

		// Token: 0x04001858 RID: 6232
		private const int STORED = 0;

		// Token: 0x04001859 RID: 6233
		private const int FAST = 1;

		// Token: 0x0400185A RID: 6234
		private const int SLOW = 2;

		// Token: 0x0400185B RID: 6235
		private const int NeedMore = 0;

		// Token: 0x0400185C RID: 6236
		private const int BlockDone = 1;

		// Token: 0x0400185D RID: 6237
		private const int FinishStarted = 2;

		// Token: 0x0400185E RID: 6238
		private const int FinishDone = 3;

		// Token: 0x0400185F RID: 6239
		private const int PRESET_DICT = 32;

		// Token: 0x04001860 RID: 6240
		private const int Z_FILTERED = 1;

		// Token: 0x04001861 RID: 6241
		private const int Z_HUFFMAN_ONLY = 2;

		// Token: 0x04001862 RID: 6242
		private const int Z_DEFAULT_STRATEGY = 0;

		// Token: 0x04001863 RID: 6243
		private const int Z_NO_FLUSH = 0;

		// Token: 0x04001864 RID: 6244
		private const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x04001865 RID: 6245
		private const int Z_SYNC_FLUSH = 2;

		// Token: 0x04001866 RID: 6246
		private const int Z_FULL_FLUSH = 3;

		// Token: 0x04001867 RID: 6247
		private const int Z_FINISH = 4;

		// Token: 0x04001868 RID: 6248
		private const int Z_OK = 0;

		// Token: 0x04001869 RID: 6249
		private const int Z_STREAM_END = 1;

		// Token: 0x0400186A RID: 6250
		private const int Z_NEED_DICT = 2;

		// Token: 0x0400186B RID: 6251
		private const int Z_ERRNO = -1;

		// Token: 0x0400186C RID: 6252
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x0400186D RID: 6253
		private const int Z_DATA_ERROR = -3;

		// Token: 0x0400186E RID: 6254
		private const int Z_MEM_ERROR = -4;

		// Token: 0x0400186F RID: 6255
		private const int Z_BUF_ERROR = -5;

		// Token: 0x04001870 RID: 6256
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x04001871 RID: 6257
		private const int INIT_STATE = 42;

		// Token: 0x04001872 RID: 6258
		private const int BUSY_STATE = 113;

		// Token: 0x04001873 RID: 6259
		private const int FINISH_STATE = 666;

		// Token: 0x04001874 RID: 6260
		private const int Z_DEFLATED = 8;

		// Token: 0x04001875 RID: 6261
		private const int STORED_BLOCK = 0;

		// Token: 0x04001876 RID: 6262
		private const int STATIC_TREES = 1;

		// Token: 0x04001877 RID: 6263
		private const int DYN_TREES = 2;

		// Token: 0x04001878 RID: 6264
		private const int Z_BINARY = 0;

		// Token: 0x04001879 RID: 6265
		private const int Z_ASCII = 1;

		// Token: 0x0400187A RID: 6266
		private const int Z_UNKNOWN = 2;

		// Token: 0x0400187B RID: 6267
		private const int Buf_size = 16;

		// Token: 0x0400187C RID: 6268
		private const int REP_3_6 = 16;

		// Token: 0x0400187D RID: 6269
		private const int REPZ_3_10 = 17;

		// Token: 0x0400187E RID: 6270
		private const int REPZ_11_138 = 18;

		// Token: 0x0400187F RID: 6271
		private const int MIN_MATCH = 3;

		// Token: 0x04001880 RID: 6272
		private const int MAX_MATCH = 258;

		// Token: 0x04001881 RID: 6273
		private const int MIN_LOOKAHEAD = 262;

		// Token: 0x04001882 RID: 6274
		private const int MAX_BITS = 15;

		// Token: 0x04001883 RID: 6275
		private const int D_CODES = 30;

		// Token: 0x04001884 RID: 6276
		private const int BL_CODES = 19;

		// Token: 0x04001885 RID: 6277
		private const int LENGTH_CODES = 29;

		// Token: 0x04001886 RID: 6278
		private const int LITERALS = 256;

		// Token: 0x04001887 RID: 6279
		private const int L_CODES = 286;

		// Token: 0x04001888 RID: 6280
		private const int HEAP_SIZE = 573;

		// Token: 0x04001889 RID: 6281
		private const int END_BLOCK = 256;

		// Token: 0x0400188A RID: 6282
		private static readonly Deflate.Config[] config_table = new Deflate.Config[10];

		// Token: 0x0400188B RID: 6283
		private static readonly string[] z_errmsg = new string[] { "need dictionary", "stream end", "", "file error", "stream error", "data error", "insufficient memory", "buffer error", "incompatible version", "" };

		// Token: 0x0400188C RID: 6284
		internal ZStream strm;

		// Token: 0x0400188D RID: 6285
		internal int status;

		// Token: 0x0400188E RID: 6286
		internal byte[] pending_buf;

		// Token: 0x0400188F RID: 6287
		internal int pending_buf_size;

		// Token: 0x04001890 RID: 6288
		internal int pending_out;

		// Token: 0x04001891 RID: 6289
		internal int pending;

		// Token: 0x04001892 RID: 6290
		internal int noheader;

		// Token: 0x04001893 RID: 6291
		internal byte data_type;

		// Token: 0x04001894 RID: 6292
		internal byte method;

		// Token: 0x04001895 RID: 6293
		internal int last_flush;

		// Token: 0x04001896 RID: 6294
		internal int w_size;

		// Token: 0x04001897 RID: 6295
		internal int w_bits;

		// Token: 0x04001898 RID: 6296
		internal int w_mask;

		// Token: 0x04001899 RID: 6297
		internal byte[] window;

		// Token: 0x0400189A RID: 6298
		internal int window_size;

		// Token: 0x0400189B RID: 6299
		internal short[] prev;

		// Token: 0x0400189C RID: 6300
		internal short[] head;

		// Token: 0x0400189D RID: 6301
		internal int ins_h;

		// Token: 0x0400189E RID: 6302
		internal int hash_size;

		// Token: 0x0400189F RID: 6303
		internal int hash_bits;

		// Token: 0x040018A0 RID: 6304
		internal int hash_mask;

		// Token: 0x040018A1 RID: 6305
		internal int hash_shift;

		// Token: 0x040018A2 RID: 6306
		internal int block_start;

		// Token: 0x040018A3 RID: 6307
		internal int match_length;

		// Token: 0x040018A4 RID: 6308
		internal int prev_match;

		// Token: 0x040018A5 RID: 6309
		internal int match_available;

		// Token: 0x040018A6 RID: 6310
		internal int strstart;

		// Token: 0x040018A7 RID: 6311
		internal int match_start;

		// Token: 0x040018A8 RID: 6312
		internal int lookahead;

		// Token: 0x040018A9 RID: 6313
		internal int prev_length;

		// Token: 0x040018AA RID: 6314
		internal int max_chain_length;

		// Token: 0x040018AB RID: 6315
		internal int max_lazy_match;

		// Token: 0x040018AC RID: 6316
		internal int level;

		// Token: 0x040018AD RID: 6317
		internal int strategy;

		// Token: 0x040018AE RID: 6318
		internal int good_match;

		// Token: 0x040018AF RID: 6319
		internal int nice_match;

		// Token: 0x040018B0 RID: 6320
		internal short[] dyn_ltree;

		// Token: 0x040018B1 RID: 6321
		internal short[] dyn_dtree;

		// Token: 0x040018B2 RID: 6322
		internal short[] bl_tree;

		// Token: 0x040018B3 RID: 6323
		internal Tree l_desc = new Tree();

		// Token: 0x040018B4 RID: 6324
		internal Tree d_desc = new Tree();

		// Token: 0x040018B5 RID: 6325
		internal Tree bl_desc = new Tree();

		// Token: 0x040018B6 RID: 6326
		internal short[] bl_count = new short[16];

		// Token: 0x040018B7 RID: 6327
		internal int[] heap = new int[573];

		// Token: 0x040018B8 RID: 6328
		internal int heap_len;

		// Token: 0x040018B9 RID: 6329
		internal int heap_max;

		// Token: 0x040018BA RID: 6330
		internal byte[] depth = new byte[573];

		// Token: 0x040018BB RID: 6331
		internal int l_buf;

		// Token: 0x040018BC RID: 6332
		internal int lit_bufsize;

		// Token: 0x040018BD RID: 6333
		internal int last_lit;

		// Token: 0x040018BE RID: 6334
		internal int d_buf;

		// Token: 0x040018BF RID: 6335
		internal int opt_len;

		// Token: 0x040018C0 RID: 6336
		internal int static_len;

		// Token: 0x040018C1 RID: 6337
		internal int matches;

		// Token: 0x040018C2 RID: 6338
		internal int last_eob_len;

		// Token: 0x040018C3 RID: 6339
		internal uint bi_buf;

		// Token: 0x040018C4 RID: 6340
		internal int bi_valid;

		// Token: 0x0200063E RID: 1598
		internal class Config
		{
			// Token: 0x0600324C RID: 12876 RVA: 0x0010FE24 File Offset: 0x0010EE24
			internal Config(int good_length, int max_lazy, int nice_length, int max_chain, int func)
			{
				this.good_length = good_length;
				this.max_lazy = max_lazy;
				this.nice_length = nice_length;
				this.max_chain = max_chain;
				this.func = func;
			}

			// Token: 0x040018C5 RID: 6341
			internal int good_length;

			// Token: 0x040018C6 RID: 6342
			internal int max_lazy;

			// Token: 0x040018C7 RID: 6343
			internal int nice_length;

			// Token: 0x040018C8 RID: 6344
			internal int max_chain;

			// Token: 0x040018C9 RID: 6345
			internal int func;
		}
	}
}

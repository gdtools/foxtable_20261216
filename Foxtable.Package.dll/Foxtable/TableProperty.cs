using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200032C RID: 812
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TableProperty
	{
		// Token: 0x06002F98 RID: 12184 RVA: 0x001359D4 File Offset: 0x00133BD4
		public TableProperty(Table A_0)
		{
			this.o0ooOO0_._o. = "";
			this.oOo_o.0. = "";
			this.O_0_.__00. = "";
			this.O_oOOo.oO_. = "";
			this.o0.0o_O. = 20;
			this.o0.__oo0OO00oO. = "";
			this.o0o0_.0. = "";
			this.OO.0O0O__. = A_0;
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06002F99 RID: 12185 RVA: 0x00135A38 File Offset: 0x00133C38
		// (set) Token: 0x06002F9A RID: 12186 RVA: 0x00135A45 File Offset: 0x00133C45
		[DefaultValue("宋体,9")]
		public Font Font
		{
			get
			{
				return this.OO.0O0O__..Font;
			}
			set
			{
				this.o0.0o_O. = value;
			}
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06002F9B RID: 12187 RVA: 0x00135A4E File Offset: 0x00133C4E
		// (set) Token: 0x06002F9C RID: 12188 RVA: 0x00135A5B File Offset: 0x00133C5B
		public bool Listmode
		{
			get
			{
				return this.OO.0O0O__..ListMode;
			}
			set
			{
				this.OO.0O0O__. = value;
			}
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06002F9D RID: 12189 RVA: 0x00135A64 File Offset: 0x00133C64
		// (set) Token: 0x06002F9E RID: 12190 RVA: 0x00135AED File Offset: 0x00133CED
		public string ColumnString
		{
			get
			{
				string text = "";
				int @fixed = this.OO.0O0O__..foxGrid.Cols.Fixed;
				int num = this.OO.0O0O__..foxGrid.Cols.Count - 1;
				for (int i = @fixed; i <= num; i++)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += "\t";
					}
					text += this.OO.0O0O__..foxGrid.Cols[i].Name;
				}
				return text;
			}
			set
			{
				this.o0ooOO0_._o. = value;
			}
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06002F9F RID: 12191 RVA: 0x00135AF6 File Offset: 0x00133CF6
		// (set) Token: 0x06002FA0 RID: 12192 RVA: 0x00135B03 File Offset: 0x00133D03
		public string GrandTotalCols
		{
			get
			{
				return this.OO.0O0O__..O0O.oO.;
			}
			set
			{
				this.OO.0O0O__..O0O.oO. = value;
			}
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06002FA1 RID: 12193 RVA: 0x00135B14 File Offset: 0x00133D14
		// (set) Token: 0x06002FA2 RID: 12194 RVA: 0x00135BA2 File Offset: 0x00133DA2
		public string ColumnWidth
		{
			get
			{
				string text = "";
				int @fixed = this.OO.0O0O__..foxGrid.Cols.Fixed;
				int num = this.OO.0O0O__..foxGrid.Cols.Count - 1;
				for (int i = @fixed; i <= num; i++)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += "\t";
					}
					text += Conversions.ToString(this.OO.0O0O__..foxGrid.Cols[i].Width);
				}
				return text;
			}
			set
			{
				this.oOo_o.0. = value;
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x00135BAC File Offset: 0x00133DAC
		// (set) Token: 0x06002FA4 RID: 12196 RVA: 0x00135C4C File Offset: 0x00133E4C
		public string ColumnVisible
		{
			get
			{
				string text = "";
				int @fixed = this.OO.0O0O__..foxGrid.Cols.Fixed;
				int num = this.OO.0O0O__..foxGrid.Cols.Count - 1;
				for (int i = @fixed; i <= num; i++)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += "\t";
					}
					if (this.OO.0O0O__..foxGrid.Cols[i].Visible)
					{
						text += Conversions.ToString(1);
					}
					else
					{
						text += Conversions.ToString(0);
					}
				}
				return text;
			}
			set
			{
				this.O_0_.__00. = value;
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06002FA5 RID: 12197 RVA: 0x00135C58 File Offset: 0x00133E58
		// (set) Token: 0x06002FA6 RID: 12198 RVA: 0x00135CD2 File Offset: 0x00133ED2
		public string FixedRowHeight
		{
			get
			{
				string text = "";
				int num = this.OO.0O0O__..foxGrid.Rows.Fixed - 1;
				for (int i = 0; i <= num; i++)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += "\t";
					}
					text += Conversions.ToString(this.OO.0O0O__..foxGrid.Rows[i].HeightDisplay);
				}
				return text;
			}
			set
			{
				this.O_oOOo.oO_. = value;
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x00135CDB File Offset: 0x00133EDB
		// (set) Token: 0x06002FA8 RID: 12200 RVA: 0x00135CF2 File Offset: 0x00133EF2
		[DefaultValue(0)]
		public int FrozenCols
		{
			get
			{
				return this.OO.0O0O__..foxGrid.Cols.Frozen;
			}
			set
			{
				this.OO.0O0O__..foxGrid.Cols.Frozen = value;
			}
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06002FA9 RID: 12201 RVA: 0x00135D0A File Offset: 0x00133F0A
		// (set) Token: 0x06002FAA RID: 12202 RVA: 0x00135D21 File Offset: 0x00133F21
		public int DefaultRowHeight
		{
			get
			{
				return this.OO.0O0O__..foxGrid.Rows.DefaultSize;
			}
			set
			{
				this.o0.0o_O. = value;
			}
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06002FAB RID: 12203 RVA: 0x00135D2C File Offset: 0x00133F2C
		// (set) Token: 0x06002FAC RID: 12204 RVA: 0x00135D60 File Offset: 0x00133F60
		[DefaultValue("")]
		public string CrossTableName
		{
			get
			{
				string result;
				if (this.OO.0O0O__..O__oO.00_o. == null)
				{
					result = "";
				}
				else
				{
					result = this.OO.0O0O__..O__oO.00_o..TableName;
				}
				return result;
			}
			set
			{
				this.OOoo0.o0O. = value;
			}
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06002FAD RID: 12205 RVA: 0x00135D6C File Offset: 0x00133F6C
		// (set) Token: 0x06002FAE RID: 12206 RVA: 0x00135DA0 File Offset: 0x00133FA0
		[DefaultValue("")]
		public string CrossTableCaption
		{
			get
			{
				string result;
				if (this.OO.0O0O__..O__oO.00_o. == null)
				{
					result = "";
				}
				else
				{
					result = this.OO.0O0O__..O__oO.00_o..Caption;
				}
				return result;
			}
			set
			{
				this.OoO.OO_. = value;
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06002FAF RID: 12207 RVA: 0x00135DAC File Offset: 0x00133FAC
		// (set) Token: 0x06002FB0 RID: 12208 RVA: 0x00135E48 File Offset: 0x00134048
		[DefaultValue("")]
		public string CrossTableHGroups
		{
			get
			{
				string result;
				if (this.OO.0O0O__..O__oO.00_o. == null)
				{
					result = "";
				}
				else
				{
					string text = "";
					try
					{
						foreach (GroupOn a_ in this.OO.0O0O__..O__oO.00_o..HGroups)
						{
							if (Operators.CompareString(text, "", true) > 0)
							{
								text += "\r";
							}
							text += O__OO0__O.O.__.(a_, false, '\n', false);
						}
					}
					finally
					{
						IEnumerator<GroupOn> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					result = text;
				}
				return result;
			}
			set
			{
				this.oo_._oOoOO_o. = value;
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x00135E54 File Offset: 0x00134054
		// (set) Token: 0x06002FB2 RID: 12210 RVA: 0x00135EF0 File Offset: 0x001340F0
		[DefaultValue("")]
		public string CrossTableVGroups
		{
			get
			{
				string result;
				if (this.OO.0O0O__..O__oO.00_o. == null)
				{
					result = "";
				}
				else
				{
					string text = "";
					try
					{
						foreach (CrossGroupOn a_ in this.OO.0O0O__..O__oO.00_o..VGroups)
						{
							if (Operators.CompareString(text, "", true) > 0)
							{
								text += "\r";
							}
							text += O__OO0__O.O.__.(a_, false, '\n', false);
						}
					}
					finally
					{
						IEnumerator<CrossGroupOn> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					result = text;
				}
				return result;
			}
			set
			{
				this.o.o00Oo. = value;
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06002FB3 RID: 12211 RVA: 0x00135EFC File Offset: 0x001340FC
		// (set) Token: 0x06002FB4 RID: 12212 RVA: 0x00135F98 File Offset: 0x00134198
		[DefaultValue("")]
		public string CrossTableTotals
		{
			get
			{
				string result;
				if (this.OO.0O0O__..O__oO.00_o. == null)
				{
					result = "";
				}
				else
				{
					string text = "";
					try
					{
						foreach (CrossTotalOn a_ in this.OO.0O0O__..O__oO.00_o..Totals)
						{
							if (Operators.CompareString(text, "", true) > 0)
							{
								text += "\r";
							}
							text += O__OO0__O.O.__.(a_, false, '\n', false);
						}
					}
					finally
					{
						IEnumerator<CrossTotalOn> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					result = text;
				}
				return result;
			}
			set
			{
				this.O_._00oO. = value;
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06002FB5 RID: 12213 RVA: 0x00135FA4 File Offset: 0x001341A4
		// (set) Token: 0x06002FB6 RID: 12214 RVA: 0x00135FD8 File Offset: 0x001341D8
		[DefaultValue("")]
		public string GroupTableName
		{
			get
			{
				string result;
				if (this.OO.0O0O__..O__oO.00_o. == null)
				{
					result = "";
				}
				else
				{
					result = this.OO.0O0O__..O__oO.00_o..TableName;
				}
				return result;
			}
			set
			{
				this.Ooooo.0o___. = value;
			}
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06002FB7 RID: 12215 RVA: 0x00135FE4 File Offset: 0x001341E4
		// (set) Token: 0x06002FB8 RID: 12216 RVA: 0x00136018 File Offset: 0x00134218
		[DefaultValue("")]
		public string GroupTableCaption
		{
			get
			{
				string result;
				if (this.OO.0O0O__..O__oO.00_o. == null)
				{
					result = "";
				}
				else
				{
					result = this.OO.0O0O__..O__oO.00_o..Caption;
				}
				return result;
			}
			set
			{
				this.Oo.oO_0oOoOoo. = value;
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x00136024 File Offset: 0x00134224
		// (set) Token: 0x06002FBA RID: 12218 RVA: 0x001360C0 File Offset: 0x001342C0
		[DefaultValue("")]
		public string GroupTableGroups
		{
			get
			{
				string result;
				if (this.OO.0O0O__..O__oO.00_o. == null)
				{
					result = "";
				}
				else
				{
					string text = "";
					try
					{
						foreach (GroupOn a_ in this.OO.0O0O__..O__oO.00_o..Groups)
						{
							if (Operators.CompareString(text, "", true) > 0)
							{
								text += "\r";
							}
							text += O__OO0__O.O.__.(a_, false, '\n', false);
						}
					}
					finally
					{
						IEnumerator<GroupOn> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					result = text;
				}
				return result;
			}
			set
			{
				this.OO0.o00o_ooOoo. = value;
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06002FBB RID: 12219 RVA: 0x001360CC File Offset: 0x001342CC
		// (set) Token: 0x06002FBC RID: 12220 RVA: 0x00136168 File Offset: 0x00134368
		[DefaultValue("")]
		public string GroupTableTotals
		{
			get
			{
				string result;
				if (this.OO.0O0O__..O__oO.00_o. == null)
				{
					result = "";
				}
				else
				{
					string text = "";
					try
					{
						foreach (TotalOn a_ in this.OO.0O0O__..O__oO.00_o..Totals)
						{
							if (Operators.CompareString(text, "", true) > 0)
							{
								text += "\r";
							}
							text += O__OO0__O.O.__.(a_, false, '\n', false);
						}
					}
					finally
					{
						IEnumerator<TotalOn> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					result = text;
				}
				return result;
			}
			set
			{
				this.O0oO.Oo. = value;
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06002FBD RID: 12221 RVA: 0x00136174 File Offset: 0x00134374
		// (set) Token: 0x06002FBE RID: 12222 RVA: 0x001361F4 File Offset: 0x001343F4
		[DefaultValue("")]
		public string SubtotalGroups
		{
			get
			{
				string text = "";
				try
				{
					foreach (SubtotalGroup a_ in this.OO.0O0O__..SubtotalGroups)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "\r";
						}
						text += O__OO0__O.O.__.(a_, false, '\n', false);
					}
				}
				finally
				{
					IEnumerator<SubtotalGroup> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				return text;
			}
			set
			{
				this.o0.__oo0OO00oO. = value;
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06002FBF RID: 12223 RVA: 0x001361FD File Offset: 0x001343FD
		// (set) Token: 0x06002FC0 RID: 12224 RVA: 0x0013620A File Offset: 0x0013440A
		[DefaultValue(false)]
		public bool GroupAboveData
		{
			get
			{
				return this.OO.0O0O__..GroupAboveData;
			}
			set
			{
				this.OO.0O0O__..GroupAboveData = value;
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06002FC1 RID: 12225 RVA: 0x00136218 File Offset: 0x00134418
		// (set) Token: 0x06002FC2 RID: 12226 RVA: 0x00136225 File Offset: 0x00134425
		[DefaultValue(false)]
		public bool TreeVisible
		{
			get
			{
				return this.OO.0O0O__..TreeVisible;
			}
			set
			{
				this.OO.0O0O__..TreeVisible = value;
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06002FC3 RID: 12227 RVA: 0x00136233 File Offset: 0x00134433
		// (set) Token: 0x06002FC4 RID: 12228 RVA: 0x00136240 File Offset: 0x00134440
		[DefaultValue(true)]
		public bool SpillNode
		{
			get
			{
				return this.OO.0O0O__..SpillNode;
			}
			set
			{
				this.OO.0O0O__..SpillNode = value;
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06002FC5 RID: 12229 RVA: 0x00136250 File Offset: 0x00134450
		// (set) Token: 0x06002FC6 RID: 12230 RVA: 0x001362CC File Offset: 0x001344CC
		[DefaultValue("")]
		public string MergeCols
		{
			get
			{
				string text = "";
				try
				{
					foreach (string str in this.OO.0O0O__..MergeCols)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += ",";
						}
						text += str;
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return text;
			}
			set
			{
				if (!string.IsNullOrEmpty(value) && Operators.CompareString(value, "", true) != 0)
				{
					string[] array = value.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length != 0)
					{
						this.OO.0O0O__..MergeCols.Clear();
						foreach (string item in array)
						{
							this.OO.0O0O__..MergeCols.Add(item);
						}
					}
				}
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06002FC7 RID: 12231 RVA: 0x0013633C File Offset: 0x0013453C
		// (set) Token: 0x06002FC8 RID: 12232 RVA: 0x00136349 File Offset: 0x00134549
		[DefaultValue("")]
		public string MergeSort
		{
			get
			{
				return this.OO.0O0O__..MergeSort;
			}
			set
			{
				this.OO.0O0O__..MergeSort = value;
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06002FC9 RID: 12233 RVA: 0x00136357 File Offset: 0x00134557
		// (set) Token: 0x06002FCA RID: 12234 RVA: 0x00136364 File Offset: 0x00134564
		[DefaultValue(0)]
		public MergeModeEnum MergeMode
		{
			get
			{
				return this.OO.0O0O__..MergeMode;
			}
			set
			{
				this.OO.0O0O__..MergeMode = value;
			}
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06002FCB RID: 12235 RVA: 0x00136374 File Offset: 0x00134574
		// (set) Token: 0x06002FCC RID: 12236 RVA: 0x001363D4 File Offset: 0x001345D4
		[DefaultValue("")]
		public string PrintInfo
		{
			get
			{
				try
				{
					if (PrinterSettings.InstalledPrinters.Count == 0)
					{
						return "";
					}
				}
				catch (Exception ex)
				{
					return "";
				}
				return O__OO0__O.O.__.(this.OO.0O0O__..PrintInfo, false, '\n', false);
			}
			set
			{
				this.o0o0_.0. = value;
			}
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x001363E0 File Offset: 0x001345E0
		internal void Restore()
		{
			int num;
			int num9;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (Operators.CompareString(this.o0ooOO0_._o., "", true) <= 0 || Operators.CompareString(this.oOo_o.0., "", true) <= 0)
				{
					goto IL_535;
				}
				IL_37:
				num2 = 3;
				string[] array = this.o0ooOO0_._o..Split(new char[]
				{
					'\t'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_51:
				num2 = 4;
				string[] array2 = this.oOo_o.0..Split(new char[]
				{
					'\t'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_6C:
				num2 = 5;
				string[] array3 = this.O_0_.__00..Split(new char[]
				{
					'\t'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_87:
				num2 = 6;
				string[] array4 = this.o0.__oo0OO00oO..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_A2:
				num2 = 7;
				int num3 = this.OO.0O0O__..foxGrid.Cols.Fixed;
				IL_BB:
				num2 = 8;
				int num4 = array.Length - 1;
				for (int i = 0; i <= num4; i++)
				{
					IL_CC:
					num2 = 9;
					if (this.OO.0O0O__..foxGrid.Cols.Contains(array[i]))
					{
						IL_ED:
						num2 = 10;
						this.OO.0O0O__..foxGrid.Cols[array[i]].Width = Convert.ToInt32(array2[i]);
						IL_118:
						num2 = 11;
						this.OO.0O0O__..foxGrid.Cols[array[i]].Move(num3);
						IL_13B:
						num2 = 12;
						if (Convert.ToInt32(array3[i]) == 1)
						{
							IL_14B:
							num2 = 13;
							this.OO.0O0O__..foxGrid.Cols[array[i]].Visible = true;
						}
						else
						{
							IL_16F:
							num2 = 15;
							this.OO.0O0O__..foxGrid.Cols[array[i]].Visible = false;
						}
						IL_191:
						num2 = 16;
						num3++;
					}
					IL_19A:
					num2 = 17;
				}
				IL_1AC:
				num2 = 18;
				this.OO.0O0O__..SubtotalGroups.Clear();
				IL_1BF:
				num2 = 19;
				foreach (string a_ in array4)
				{
					IL_1D2:
					num2 = 20;
					SubtotalGroup subtotalGroup = new SubtotalGroup();
					IL_1DC:
					num2 = 21;
					O__OO0__O.oO_OO0.OOoOO.(subtotalGroup, a_, '\n');
					IL_1EA:
					num2 = 22;
					this.OO.0O0O__..SubtotalGroups.Add(subtotalGroup);
					IL_1FF:
					num2 = 23;
				}
				IL_210:
				num2 = 24;
				if (Operators.CompareString(this.OO0.o00o_ooOoo., "", true) <= 0 || Operators.CompareString(this.O0oO.Oo., "", true) <= 0)
				{
					goto IL_362;
				}
				IL_241:
				num2 = 25;
				GroupTableBuilder groupTableBuilder = new GroupTableBuilder();
				IL_24B:
				num2 = 26;
				groupTableBuilder.TableName = this.Ooooo.0o___.;
				IL_25B:
				num2 = 27;
				groupTableBuilder.Caption = this.Oo.oO_0oOoOoo.;
				IL_26B:
				num2 = 28;
				groupTableBuilder.SourceDataTable = this.OO.0O0O__..DataTable;
				IL_280:
				num2 = 29;
				string[] array6 = this.OO0.o00o_ooOoo..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_29C:
				num2 = 30;
				string[] array7 = this.O0oO.Oo..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_2B8:
				num2 = 31;
				foreach (string a_2 in array6)
				{
					IL_2CB:
					num2 = 32;
					GroupOn groupOn = new GroupOn();
					IL_2D5:
					num2 = 33;
					O__OO0__O.oO_OO0.OOoOO.(groupOn, a_2, '\n');
					IL_2E3:
					num2 = 34;
					groupTableBuilder.Groups.Add(groupOn);
					IL_2F4:
					num2 = 35;
				}
				IL_305:
				num2 = 36;
				foreach (string a_3 in array7)
				{
					IL_318:
					num2 = 37;
					TotalOn totalOn = new TotalOn();
					IL_322:
					num2 = 38;
					O__OO0__O.oO_OO0.OOoOO.(totalOn, a_3, '\n');
					IL_330:
					num2 = 39;
					groupTableBuilder.Totals.Add(totalOn);
					IL_341:
					num2 = 40;
				}
				IL_352:
				num2 = 41;
				this.OO.0O0O__..O__oO.00_o. = groupTableBuilder;
				IL_362:
				num2 = 42;
				if (Operators.CompareString(this.oo_._oOoOO_o., "", true) <= 0 || Operators.CompareString(this.o.o00Oo., "", true) <= 0 || Operators.CompareString(this.O_._00oO., "", true) <= 0)
				{
					goto IL_535;
				}
				IL_3AA:
				num2 = 43;
				CrossTableBuilder crossTableBuilder = new CrossTableBuilder();
				IL_3B4:
				num2 = 44;
				crossTableBuilder.TableName = this.OOoo0.o0O.;
				IL_3C4:
				num2 = 45;
				crossTableBuilder.Caption = this.OoO.OO_.;
				IL_3D4:
				num2 = 46;
				crossTableBuilder.SourceDataTable = this.OO.0O0O__..DataTable;
				IL_3E9:
				num2 = 47;
				string[] array10 = this.oo_._oOoOO_o..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_405:
				num2 = 48;
				string[] array11 = this.o.o00Oo..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_421:
				num2 = 49;
				string[] array12 = this.O_._00oO..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_43D:
				num2 = 50;
				foreach (string a_4 in array10)
				{
					IL_450:
					num2 = 51;
					GroupOn groupOn2 = new GroupOn();
					IL_45A:
					num2 = 52;
					O__OO0__O.oO_OO0.OOoOO.(groupOn2, a_4, '\n');
					IL_468:
					num2 = 53;
					crossTableBuilder.HGroups.Add(groupOn2);
					IL_479:
					num2 = 54;
				}
				IL_48A:
				num2 = 55;
				foreach (string a_5 in array11)
				{
					IL_49D:
					num2 = 56;
					CrossGroupOn crossGroupOn = new CrossGroupOn();
					IL_4A7:
					num2 = 57;
					O__OO0__O.oO_OO0.OOoOO.(crossGroupOn, a_5, '\n');
					IL_4B5:
					num2 = 58;
					crossTableBuilder.VGroups.Add(crossGroupOn);
					IL_4C6:
					num2 = 59;
				}
				IL_4D7:
				num2 = 60;
				foreach (string a_6 in array12)
				{
					IL_4EA:
					num2 = 61;
					CrossTotalOn crossTotalOn = new CrossTotalOn(false);
					IL_4F5:
					num2 = 62;
					O__OO0__O.oO_OO0.OOoOO.(crossTotalOn, a_6, '\n');
					IL_503:
					num2 = 63;
					crossTableBuilder.Totals.Add(crossTotalOn);
					IL_514:
					num2 = 64;
				}
				IL_525:
				num2 = 65;
				this.OO.0O0O__..O__oO.00_o. = crossTableBuilder;
				IL_535:
				num2 = 66;
				this.OO.0O0O__..o._0o_o000. = this.o0o0_.0.;
				IL_549:
				num2 = 67;
				if (this.o0.0o_O. == null)
				{
					goto IL_56D;
				}
				IL_554:
				num2 = 68;
				this.OO.0O0O__..foxGrid.Font = this.o0.0o_O.;
				IL_56D:
				num2 = 69;
				this.OO.0O0O__..ListMode = this.OO.0O0O__.;
				IL_581:
				num2 = 70;
				this.OO.0O0O__..foxGrid.Rows.DefaultSize = this.o0.0o_O.;
				IL_59F:
				num2 = 71;
				if (Operators.CompareString(this.o0ooOO0_._o., "", true) <= 0 || Operators.CompareString(this.oOo_o.0., "", true) <= 0)
				{
					goto IL_657;
				}
				IL_5D0:
				num2 = 72;
				string[] array16 = this.O_oOOo.oO_..Split(new char[]
				{
					'\t'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_5EC:
				num2 = 73;
				int num6 = Math.Min(array16.Length - 1, this.OO.0O0O__..foxGrid.Rows.Fixed - 1);
				for (int num7 = 0; num7 <= num6; num7++)
				{
					IL_618:
					num2 = 74;
					int height = int.Parse(array16[num7]);
					IL_627:
					num2 = 75;
					this.OO.0O0O__..foxGrid.Rows[num7].Height = height;
					IL_648:
					num2 = 76;
				}
				IL_657:
				goto IL_7DD;
				IL_65C:
				int num8 = num9 + 1;
				num9 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num8);
				IL_79E:
				goto IL_7D2;
				IL_7A0:
				num9 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_7B0:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num9 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_7A0;
			}
			IL_7D2:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_7DD:
			if (num9 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06002FCE RID: 12238 RVA: 0x00136BF0 File Offset: 0x00134DF0
		// (set) Token: 0x06002FCF RID: 12239 RVA: 0x00136BFD File Offset: 0x00134DFD
		[DefaultValue(1)]
		public DockAreaEnum DockArea
		{
			get
			{
				return this.OO.0O0O__.._frdDockArea;
			}
			set
			{
				this.OO.0O0O__.._frdDockArea = value;
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06002FD0 RID: 12240 RVA: 0x00136C0B File Offset: 0x00134E0B
		// (set) Token: 0x06002FD1 RID: 12241 RVA: 0x00136C18 File Offset: 0x00134E18
		[DefaultValue(false)]
		public bool DockTitle
		{
			get
			{
				return this.OO.0O0O__.._frdDockTitle;
			}
			set
			{
				this.OO.0O0O__.._frdDockTitle = value;
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06002FD2 RID: 12242 RVA: 0x00136C26 File Offset: 0x00134E26
		// (set) Token: 0x06002FD3 RID: 12243 RVA: 0x00136C33 File Offset: 0x00134E33
		[DefaultValue(true)]
		public bool AutoOpen
		{
			get
			{
				return this.OO.0O0O__.._frdAutoOpen;
			}
			set
			{
				this.OO.0O0O__.._frdAutoOpen = value;
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06002FD4 RID: 12244 RVA: 0x00136C41 File Offset: 0x00134E41
		// (set) Token: 0x06002FD5 RID: 12245 RVA: 0x00136C4E File Offset: 0x00134E4E
		[DefaultValue(false)]
		public bool AutoHide
		{
			get
			{
				return this.OO.0O0O__.._frdAutoHide;
			}
			set
			{
				this.OO.0O0O__.._frdAutoHide = value;
			}
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06002FD6 RID: 12246 RVA: 0x00136C5C File Offset: 0x00134E5C
		// (set) Token: 0x06002FD7 RID: 12247 RVA: 0x00136C69 File Offset: 0x00134E69
		[DefaultValue(true)]
		public bool AllowClose
		{
			get
			{
				return this.OO.0O0O__.._frdAllowClose;
			}
			set
			{
				this.OO.0O0O__.._frdAllowClose = value;
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06002FD8 RID: 12248 RVA: 0x00136C77 File Offset: 0x00134E77
		// (set) Token: 0x06002FD9 RID: 12249 RVA: 0x00136C84 File Offset: 0x00134E84
		[DefaultValue(true)]
		public bool ShowCaption
		{
			get
			{
				return this.OO.0O0O__.._frdShowCaption;
			}
			set
			{
				this.OO.0O0O__.._frdShowCaption = value;
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06002FDA RID: 12250 RVA: 0x00136C92 File Offset: 0x00134E92
		// (set) Token: 0x06002FDB RID: 12251 RVA: 0x00136C9F File Offset: 0x00134E9F
		[DefaultValue("")]
		public string FilterTreeColumns
		{
			get
			{
				return this.OO.0O0O__..o_OO_o0O0.00__.;
			}
			set
			{
				this.OO.0O0O__..o_OO_o0O0.00__. = value;
			}
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06002FDC RID: 12252 RVA: 0x00136CAD File Offset: 0x00134EAD
		// (set) Token: 0x06002FDD RID: 12253 RVA: 0x00136CBA File Offset: 0x00134EBA
		[DefaultValue(0)]
		public OO_OOo_00 InlineTreeType
		{
			get
			{
				return this.OO.0O0O__..O__oO.00_o.;
			}
			set
			{
				this.OO.0O0O__..O__oO.00_o. = value;
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06002FDE RID: 12254 RVA: 0x00136CC8 File Offset: 0x00134EC8
		// (set) Token: 0x06002FDF RID: 12255 RVA: 0x00136CD5 File Offset: 0x00134ED5
		[DefaultValue("")]
		public string FilterParentCol
		{
			get
			{
				return this.OO.0O0O__..O0._00ooO0oo0.;
			}
			set
			{
				this.OO.0O0O__..O0._00ooO0oo0. = value;
			}
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x06002FE0 RID: 12256 RVA: 0x00136CE3 File Offset: 0x00134EE3
		// (set) Token: 0x06002FE1 RID: 12257 RVA: 0x00136CF0 File Offset: 0x00134EF0
		[DefaultValue(0)]
		public int AutoFold
		{
			get
			{
				return this.OO.0O0O__..oOo_000O_.o0_.;
			}
			set
			{
				this.OO.0O0O__..oOo_000O_.o0_. = value;
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06002FE2 RID: 12258 RVA: 0x00136CFE File Offset: 0x00134EFE
		// (set) Token: 0x06002FE3 RID: 12259 RVA: 0x00136D0B File Offset: 0x00134F0B
		[DefaultValue(false)]
		public bool ShowGridTree
		{
			get
			{
				return this.OO.0O0O__..Oo0O.O__.;
			}
			set
			{
				this.OO.0O0O__..Oo0O.O__. = value;
			}
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x00136D19 File Offset: 0x00134F19
		// (set) Token: 0x06002FE5 RID: 12261 RVA: 0x00136D26 File Offset: 0x00134F26
		[DefaultValue("")]
		public string FilterValueCol
		{
			get
			{
				return this.OO.0O0O__..ooOoO.ooo.;
			}
			set
			{
				this.OO.0O0O__..ooOoO.ooo. = value;
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x00136D34 File Offset: 0x00134F34
		// (set) Token: 0x06002FE7 RID: 12263 RVA: 0x00136D41 File Offset: 0x00134F41
		[DefaultValue("")]
		public string FilterSortCol
		{
			get
			{
				return this.OO.0O0O__..O_o.__.;
			}
			set
			{
				this.OO.0O0O__..O_o.__. = value;
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06002FE8 RID: 12264 RVA: 0x00136D4F File Offset: 0x00134F4F
		// (set) Token: 0x06002FE9 RID: 12265 RVA: 0x00136D5C File Offset: 0x00134F5C
		[DefaultValue("")]
		public string FilterChildCol
		{
			get
			{
				return this.OO.0O0O__..oO__.o0.;
			}
			set
			{
				this.OO.0O0O__..oO__.o0. = value;
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06002FEA RID: 12266 RVA: 0x00136D6A File Offset: 0x00134F6A
		// (set) Token: 0x06002FEB RID: 12267 RVA: 0x00136D77 File Offset: 0x00134F77
		[DefaultValue("")]
		public string FilterCaptionCol
		{
			get
			{
				return this.OO.0O0O__..oo.oOO_0.;
			}
			set
			{
				this.OO.0O0O__..oo.oOO_0. = value;
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06002FEC RID: 12268 RVA: 0x00136D85 File Offset: 0x00134F85
		// (set) Token: 0x06002FED RID: 12269 RVA: 0x00136D92 File Offset: 0x00134F92
		[DefaultValue(false)]
		public bool FilterTreeSortDesc
		{
			get
			{
				return this.OO.0O0O__..O_OOo_O.0_.;
			}
			set
			{
				this.OO.0O0O__..O_OOo_O.0_. = value;
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06002FEE RID: 12270 RVA: 0x00136DA0 File Offset: 0x00134FA0
		// (set) Token: 0x06002FEF RID: 12271 RVA: 0x00136DAD File Offset: 0x00134FAD
		[DefaultValue(false)]
		public bool IncludeSubProduct
		{
			get
			{
				return this.OO.0O0O__..O__Ooo.O.;
			}
			set
			{
				this.OO.0O0O__..O__Ooo.O. = value;
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06002FF0 RID: 12272 RVA: 0x00136DBB File Offset: 0x00134FBB
		// (set) Token: 0x06002FF1 RID: 12273 RVA: 0x00136DC8 File Offset: 0x00134FC8
		[DefaultValue(false)]
		public bool InlineTreeAutoSum
		{
			get
			{
				return this.OO.0O0O__..O.00o00.;
			}
			set
			{
				this.OO.0O0O__..O.00o00. = value;
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06002FF2 RID: 12274 RVA: 0x00136DD6 File Offset: 0x00134FD6
		// (set) Token: 0x06002FF3 RID: 12275 RVA: 0x00136DE3 File Offset: 0x00134FE3
		[DefaultValue(false)]
		public bool InlineTreeMergeSubtotal
		{
			get
			{
				return this.OO.0O0O__..O00.oOO.;
			}
			set
			{
				this.OO.0O0O__..O00.oOO. = value;
			}
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06002FF4 RID: 12276 RVA: 0x00136DF1 File Offset: 0x00134FF1
		// (set) Token: 0x06002FF5 RID: 12277 RVA: 0x00136DFE File Offset: 0x00134FFE
		[DefaultValue("")]
		public string FilterTreePathCol
		{
			get
			{
				return this.OO.0O0O__..ooo.0O_oo.;
			}
			set
			{
				this.OO.0O0O__..ooo.0O_oo. = value;
			}
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06002FF6 RID: 12278 RVA: 0x00136E0C File Offset: 0x0013500C
		// (set) Token: 0x06002FF7 RID: 12279 RVA: 0x00136E1E File Offset: 0x0013501E
		[DefaultValue("")]
		public string FilterTreeSeparator
		{
			get
			{
				return Conversions.ToString(this.OO.0O0O__..o0OO0_O.oo.);
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.OO.0O0O__..o0OO0_O.oo. = value[0];
					return;
				}
				this.OO.0O0O__..o0OO0_O.oo. = '\0';
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06002FF8 RID: 12280 RVA: 0x00136E4E File Offset: 0x0013504E
		// (set) Token: 0x06002FF9 RID: 12281 RVA: 0x00136E5B File Offset: 0x0013505B
		[DefaultValue("")]
		public string FilterTreeLengths
		{
			get
			{
				return this.OO.0O0O__..Ooo_.0.;
			}
			set
			{
				this.OO.0O0O__..Ooo_.0. = value;
			}
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06002FFA RID: 12282 RVA: 0x00136E69 File Offset: 0x00135069
		// (set) Token: 0x06002FFB RID: 12283 RVA: 0x00136E76 File Offset: 0x00135076
		[DefaultValue("")]
		public string loadTreeColumns
		{
			get
			{
				return this.OO.0O0O__..o_oO.0o_O0__.;
			}
			set
			{
				this.OO.0O0O__..o_oO.0o_O0__. = value;
			}
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06002FFC RID: 12284 RVA: 0x00136E84 File Offset: 0x00135084
		// (set) Token: 0x06002FFD RID: 12285 RVA: 0x00136E91 File Offset: 0x00135091
		[DefaultValue(10000)]
		public int LoadTreePageRows
		{
			get
			{
				return this.OO.0O0O__..o._0o_o000.;
			}
			set
			{
				this.OO.0O0O__..o._0o_o000. = value;
			}
		}

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06002FFE RID: 12286 RVA: 0x00136E9F File Offset: 0x0013509F
		// (set) Token: 0x06002FFF RID: 12287 RVA: 0x00136EAC File Offset: 0x001350AC
		[DefaultValue("")]
		public string LoadTreePageOver
		{
			get
			{
				return this.OO.0O0O__..oO0o.O.;
			}
			set
			{
				this.OO.0O0O__..oO0o.O. = value;
			}
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06003000 RID: 12288 RVA: 0x00136EBA File Offset: 0x001350BA
		// (set) Token: 0x06003001 RID: 12289 RVA: 0x00136EC7 File Offset: 0x001350C7
		[DefaultValue(false)]
		public bool AutoOpenLoadTree
		{
			get
			{
				return this.OO.0O0O__..Oo0oO.0O0Oo_o.;
			}
			set
			{
				this.OO.0O0O__..Oo0oO.0O0Oo_o. = value;
			}
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06003002 RID: 12290 RVA: 0x00136ED5 File Offset: 0x001350D5
		// (set) Token: 0x06003003 RID: 12291 RVA: 0x00136EE2 File Offset: 0x001350E2
		[DefaultValue(true)]
		public bool TreeUnique
		{
			get
			{
				return this.OO.0O0O__..oo.000.;
			}
			set
			{
				this.OO.0O0O__..oo.000. = value;
			}
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06003004 RID: 12292 RVA: 0x00136EF0 File Offset: 0x001350F0
		// (set) Token: 0x06003005 RID: 12293 RVA: 0x00136EFD File Offset: 0x001350FD
		[DefaultValue(false)]
		public bool AutoOpenFilterTree
		{
			get
			{
				return this.OO.0O0O__..oO0_o.OOooo.;
			}
			set
			{
				this.OO.0O0O__..oO0_o.OOooo. = value;
			}
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06003006 RID: 12294 RVA: 0x00136F0B File Offset: 0x0013510B
		// (set) Token: 0x06003007 RID: 12295 RVA: 0x00136F18 File Offset: 0x00135118
		[DefaultValue(false)]
		public bool LoadReverse
		{
			get
			{
				return this.OO.0O0O__..oo0_OO00_O0_.0.;
			}
			set
			{
				this.OO.0O0O__..oo0_OO00_O0_.0. = value;
			}
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06003008 RID: 12296 RVA: 0x00136F26 File Offset: 0x00135126
		// (set) Token: 0x06003009 RID: 12297 RVA: 0x00136F33 File Offset: 0x00135133
		[DefaultValue(false)]
		public bool AutoGrandTotal
		{
			get
			{
				return this.OO.0O0O__..O._o0O0O_0_O.;
			}
			set
			{
				this.OO.0O0O__..O._o0O0O_0_O. = value;
			}
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x0600300A RID: 12298 RVA: 0x00136F41 File Offset: 0x00135141
		// (set) Token: 0x0600300B RID: 12299 RVA: 0x00136F4E File Offset: 0x0013514E
		[DefaultValue("")]
		public string GridTreeParentCol
		{
			get
			{
				return this.OO.0O0O__..o0_00O.00oo.;
			}
			set
			{
				this.OO.0O0O__..o0_00O.00oo. = value;
			}
		}

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x0600300C RID: 12300 RVA: 0x00136F5C File Offset: 0x0013515C
		// (set) Token: 0x0600300D RID: 12301 RVA: 0x00136F69 File Offset: 0x00135169
		[DefaultValue("")]
		public string GridTreeChildCol
		{
			get
			{
				return this.OO.0O0O__..O__oOO_.0o_.;
			}
			set
			{
				this.OO.0O0O__..O__oOO_.0o_. = value;
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x0600300E RID: 12302 RVA: 0x00136F77 File Offset: 0x00135177
		// (set) Token: 0x0600300F RID: 12303 RVA: 0x00136F84 File Offset: 0x00135184
		[DefaultValue("")]
		public string GridTreeSortCol
		{
			get
			{
				return this.OO.0O0O__..Oo_._O_0OOoO.;
			}
			set
			{
				this.OO.0O0O__..Oo_._O_0OOoO. = value;
			}
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x00136F92 File Offset: 0x00135192
		// (set) Token: 0x06003011 RID: 12305 RVA: 0x00136F9F File Offset: 0x0013519F
		[DefaultValue(false)]
		public bool GridTreeSortDesc
		{
			get
			{
				return this.OO.0O0O__..O.O__O.;
			}
			set
			{
				this.OO.0O0O__..O.O__O. = value;
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06003012 RID: 12306 RVA: 0x00136FAD File Offset: 0x001351AD
		// (set) Token: 0x06003013 RID: 12307 RVA: 0x00136FBA File Offset: 0x001351BA
		[DefaultValue(false)]
		public bool GridTreeUseStyle
		{
			get
			{
				return this.OO.0O0O__..oo.00_oo00_o.;
			}
			set
			{
				this.OO.0O0O__..oo.00_oo00_o. = value;
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06003014 RID: 12308 RVA: 0x00136FC8 File Offset: 0x001351C8
		// (set) Token: 0x06003015 RID: 12309 RVA: 0x00136FD5 File Offset: 0x001351D5
		[DefaultValue("")]
		public string GridTreePathCol
		{
			get
			{
				return this.OO.0O0O__..o0o.00_00.;
			}
			set
			{
				this.OO.0O0O__..o0o.00_00. = value;
			}
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06003016 RID: 12310 RVA: 0x00136FE3 File Offset: 0x001351E3
		// (set) Token: 0x06003017 RID: 12311 RVA: 0x00136FF0 File Offset: 0x001351F0
		[DefaultValue("")]
		public string GridTreeCaptionCol
		{
			get
			{
				return this.OO.0O0O__..OO_oo__._O0_.;
			}
			set
			{
				this.OO.0O0O__..OO_oo__._O0_. = value;
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06003018 RID: 12312 RVA: 0x00136FFE File Offset: 0x001351FE
		// (set) Token: 0x06003019 RID: 12313 RVA: 0x0013700B File Offset: 0x0013520B
		[DefaultValue("")]
		public string GridTreeSeprtor
		{
			get
			{
				return this.OO.0O0O__..Ooo.0o.;
			}
			set
			{
				this.OO.0O0O__..Ooo.0o. = value;
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x0600301A RID: 12314 RVA: 0x00137019 File Offset: 0x00135219
		// (set) Token: 0x0600301B RID: 12315 RVA: 0x00137026 File Offset: 0x00135226
		[DefaultValue("")]
		public string GridTreeLengths
		{
			get
			{
				return this.OO.0O0O__..OO0_0o.0_OO.;
			}
			set
			{
				this.OO.0O0O__..OO0_0o.0_OO. = value;
			}
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x0600301C RID: 12316 RVA: 0x00137034 File Offset: 0x00135234
		// (set) Token: 0x0600301D RID: 12317 RVA: 0x00137041 File Offset: 0x00135241
		[DefaultValue("")]
		public string GridTreeGroups
		{
			get
			{
				return this.OO.0O0O__..oO_OO0.o.;
			}
			set
			{
				this.OO.0O0O__..oO_OO0.o. = value;
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x0600301E RID: 12318 RVA: 0x0013704F File Offset: 0x0013524F
		// (set) Token: 0x0600301F RID: 12319 RVA: 0x0013705C File Offset: 0x0013525C
		[DefaultValue("")]
		public string GridValueGroups
		{
			get
			{
				return this.OO.0O0O__..Oo_.0_oO_Oo_00.;
			}
			set
			{
				this.OO.0O0O__..Oo_.0_oO_Oo_00. = value;
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06003020 RID: 12320 RVA: 0x0013706A File Offset: 0x0013526A
		// (set) Token: 0x06003021 RID: 12321 RVA: 0x00137077 File Offset: 0x00135277
		[DefaultValue(0)]
		public int GridTreeExpandLevel
		{
			get
			{
				return this.OO.0O0O__..o_O_00_OO_.0O.;
			}
			set
			{
				this.OO.0O0O__..o_O_00_OO_.0O. = value;
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06003022 RID: 12322 RVA: 0x00137085 File Offset: 0x00135285
		// (set) Token: 0x06003023 RID: 12323 RVA: 0x00137097 File Offset: 0x00135297
		[DefaultValue(false)]
		public bool InlineIncludeParentKey
		{
			get
			{
				return this.OO.0O0O__..O_O0.OO_0Oo0O_..IncludeParentCol;
			}
			set
			{
				this.OO.0O0O__..O_O0.OO_0Oo0O_..IncludeParentCol = value;
			}
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06003024 RID: 12324 RVA: 0x001370AC File Offset: 0x001352AC
		// (set) Token: 0x06003025 RID: 12325 RVA: 0x001370FC File Offset: 0x001352FC
		[DefaultValue(false)]
		public bool InlineShowGridTree
		{
			get
			{
				bool result;
				if (Operators.CompareString(this.OO.0O0O__..O_O0.OO_0Oo0O_..TableName, "", true) > 0)
				{
					result = this.OO.0O0O__..O_O0.OO_0Oo0O_..GridTree;
				}
				else
				{
					result = this.OO.0O0O__..O_O0.OO_0Oo0O_..GridTree;
				}
				return result;
			}
			set
			{
				this.OO.0O0O__..O_O0.OO_0Oo0O_..GridTree = value;
				this.OO.0O0O__..O_O0.OO_0Oo0O_..GridTree = value;
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06003026 RID: 12326 RVA: 0x00137120 File Offset: 0x00135320
		// (set) Token: 0x06003027 RID: 12327 RVA: 0x00137170 File Offset: 0x00135370
		[DefaultValue(false)]
		public bool InlineOnlyGroupRows
		{
			get
			{
				bool result;
				if (Operators.CompareString(this.OO.0O0O__..O_O0.OO_0Oo0O_..TableName, "", true) > 0)
				{
					result = this.OO.0O0O__..O_O0.OO_0Oo0O_..OnlyGroupRows;
				}
				else
				{
					result = this.OO.0O0O__..O_O0.OO_0Oo0O_..OnlyGroupRows;
				}
				return result;
			}
			set
			{
				this.OO.0O0O__..O_O0.OO_0Oo0O_..OnlyGroupRows = value;
				this.OO.0O0O__..O_O0.OO_0Oo0O_..OnlyGroupRows = value;
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06003028 RID: 12328 RVA: 0x00137194 File Offset: 0x00135394
		// (set) Token: 0x06003029 RID: 12329 RVA: 0x001371E4 File Offset: 0x001353E4
		[DefaultValue(false)]
		public bool ShowTreeInParentCol
		{
			get
			{
				bool result;
				if (Operators.CompareString(this.OO.0O0O__..O_O0.OO_0Oo0O_..TableName, "", true) > 0)
				{
					result = this.OO.0O0O__..O_O0.OO_0Oo0O_..ShowTreeInParentCol;
				}
				else
				{
					result = this.OO.0O0O__..O_O0.OO_0Oo0O_..ShowTreeInPathCol;
				}
				return result;
			}
			set
			{
				this.OO.0O0O__..O_O0.OO_0Oo0O_..ShowTreeInParentCol = value;
				this.OO.0O0O__..O_O0.OO_0Oo0O_..ShowTreeInPathCol = value;
			}
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x0600302A RID: 12330 RVA: 0x00137208 File Offset: 0x00135408
		// (set) Token: 0x0600302B RID: 12331 RVA: 0x001372B4 File Offset: 0x001354B4
		[DefaultValue("")]
		public string InlineGroupAdditions
		{
			get
			{
				string text = "";
				try
				{
					foreach (o0_0_0oO o0_0_0oO in this.OO.0O0O__..O_O0.OO_0Oo0O_..Additions)
					{
						text = string.Join(",", new string[]
						{
							o0_0_0oO.o__O_0.O_OOo.().Name,
							o0_0_0oO.oo0oO0.__00O.(),
							o0_0_0oO.oOoo.0O_.(),
							o0_0_0oO.oOoO_oO.O.()
						}) + "\t";
					}
				}
				finally
				{
					IEnumerator<o0_0_0oO> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				return text.Trim(new char[]
				{
					'\t'
				});
			}
			set
			{
				this.OO.0O0O__..O_O0.OO_0Oo0O_..Additions.Clear();
				checked
				{
					if (Operators.CompareString(value, "", true) > 0)
					{
						string[] array = value.Split(new char[]
						{
							'\t'
						});
						for (int i = 0; i < array.Length; i++)
						{
							string[] array2 = array[i].Split(new char[]
							{
								','
							});
							if (array2.Length == 4 && OO_00oOO.DataTables.Contains(array2[0]))
							{
								DataTable dataTable = OO_00oOO.DataTables[array2[0]];
								if (dataTable.BaseTable.Columns.Contains(array2[1]) && dataTable.BaseTable.Columns.Contains(array2[2]))
								{
									this.OO.0O0O__..O_O0.OO_0Oo0O_..Additions.Add(dataTable, array2[1], array2[2], array2[3]);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x0600302C RID: 12332 RVA: 0x00137390 File Offset: 0x00135590
		// (set) Token: 0x0600302D RID: 12333 RVA: 0x0013743C File Offset: 0x0013563C
		[DefaultValue("")]
		public string LayersGroupAdditions
		{
			get
			{
				string text = "";
				try
				{
					foreach (o0_0_0oO o0_0_0oO in this.OO.0O0O__..O_O0.OO_0Oo0O_..Additions)
					{
						text = string.Join(",", new string[]
						{
							o0_0_0oO.o__O_0.O_OOo.().Name,
							o0_0_0oO.oo0oO0.__00O.(),
							o0_0_0oO.oOoo.0O_.(),
							o0_0_0oO.oOoO_oO.O.()
						}) + "\t";
					}
				}
				finally
				{
					IEnumerator<o0_0_0oO> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				return text.Trim(new char[]
				{
					'\t'
				});
			}
			set
			{
				this.OO.0O0O__..O_O0.OO_0Oo0O_..Additions.Clear();
				checked
				{
					if (Operators.CompareString(value, "", true) > 0)
					{
						string[] array = value.Split(new char[]
						{
							'\t'
						});
						for (int i = 0; i < array.Length; i++)
						{
							string[] array2 = array[i].Split(new char[]
							{
								','
							});
							if (array2.Length == 4 && OO_00oOO.DataTables.Contains(array2[0]))
							{
								DataTable dataTable = OO_00oOO.DataTables[array2[0]];
								if (dataTable.BaseTable.Columns.Contains(array2[1]) && dataTable.BaseTable.Columns.Contains(array2[2]))
								{
									this.OO.0O0O__..O_O0.OO_0Oo0O_..Additions.Add(dataTable, array2[1], array2[2], array2[3]);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x0600302E RID: 12334 RVA: 0x00137518 File Offset: 0x00135718
		// (set) Token: 0x0600302F RID: 12335 RVA: 0x00137568 File Offset: 0x00135768
		[DefaultValue(0)]
		public int InlineExpandLevel
		{
			get
			{
				int result;
				if (Operators.CompareString(this.OO.0O0O__..O_O0.OO_0Oo0O_..TableName, "", true) > 0)
				{
					result = this.OO.0O0O__..O_O0.OO_0Oo0O_..ExpandTo;
				}
				else
				{
					result = this.OO.0O0O__..O_O0.OO_0Oo0O_..ExpandTo;
				}
				return result;
			}
			set
			{
				this.OO.0O0O__..O_O0.OO_0Oo0O_..ExpandTo = value;
				this.OO.0O0O__..O_O0.OO_0Oo0O_..ExpandTo = value;
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x0013758C File Offset: 0x0013578C
		// (set) Token: 0x06003031 RID: 12337 RVA: 0x001375DC File Offset: 0x001357DC
		[DefaultValue(0)]
		public int InlinePreserveTolevel
		{
			get
			{
				int result;
				if (Operators.CompareString(this.OO.0O0O__..O_O0.OO_0Oo0O_..TableName, "", true) > 0)
				{
					result = this.OO.0O0O__..O_O0.OO_0Oo0O_..PreserveTo;
				}
				else
				{
					result = this.OO.0O0O__..O_O0.OO_0Oo0O_..PreserveTo;
				}
				return result;
			}
			set
			{
				this.OO.0O0O__..O_O0.OO_0Oo0O_..PreserveTo = value;
				this.OO.0O0O__..O_O0.OO_0Oo0O_..PreserveTo = value;
			}
		}

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06003032 RID: 12338 RVA: 0x00137600 File Offset: 0x00135800
		// (set) Token: 0x06003033 RID: 12339 RVA: 0x00137612 File Offset: 0x00135812
		[DefaultValue("")]
		public string InlineTableName
		{
			get
			{
				return this.OO.0O0O__..O_O0.OO_0Oo0O_..TableName;
			}
			set
			{
				this.OO.0O0O__..O_O0.OO_0Oo0O_..TableName = value;
			}
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06003034 RID: 12340 RVA: 0x00137625 File Offset: 0x00135825
		// (set) Token: 0x06003035 RID: 12341 RVA: 0x00137637 File Offset: 0x00135837
		[DefaultValue("")]
		public string LayersTableName
		{
			get
			{
				return this.OO.0O0O__..O_O0.OO_0Oo0O_..TableName;
			}
			set
			{
				this.OO.0O0O__..O_O0.OO_0Oo0O_..TableName = value;
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06003036 RID: 12342 RVA: 0x0013764C File Offset: 0x0013584C
		// (set) Token: 0x06003037 RID: 12343 RVA: 0x00137750 File Offset: 0x00135950
		[DefaultValue("")]
		public string InlieGroupTotals
		{
			get
			{
				List<O0o_0> list;
				if (Operators.CompareString(this.OO.0O0O__..O_O0.OO_0Oo0O_..TableName, "", true) > 0)
				{
					list = this.OO.0O0O__..O_O0.OO_0Oo0O_..Totals;
				}
				else
				{
					list = this.OO.0O0O__..O_O0.OO_0Oo0O_..Totals;
				}
				string text = "";
				try
				{
					foreach (O0o_0 o0o_ in list)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "\r";
						}
						text = string.Concat(new string[]
						{
							text,
							o0o_.O_._0o0oo_Oo.(),
							"\t",
							o0o_.O_O0o._O.(),
							"\t",
							Conversions.ToString((int)o0o_.O_._0o0oo_Oo.()),
							"\t",
							Conversions.ToString((int)o0o_.O_._0o0oo_Oo.())
						});
					}
				}
				finally
				{
					List<O0o_0>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return text;
			}
			set
			{
				int num;
				int num4;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					string[] array = value.Split(new char[]
					{
						'\r'
					});
					IL_1B:
					num2 = 3;
					foreach (string text in array)
					{
						IL_2F:
						num2 = 4;
						string[] array3 = text.Split(new char[]
						{
							'\t'
						});
						IL_45:
						num2 = 5;
						if (Operators.CompareString(this.OO.0O0O__..O_O0.OO_0Oo0O_..TableName, "", true) > 0)
						{
							IL_65:
							num2 = 6;
							this.OO.0O0O__..O_O0.OO_0Oo0O_..AddTotal(array3[0], array3[1], (AggregateRange)Conversions.ToInteger(array3[2]), (AggregateType)Conversions.ToInteger(array3[3]));
						}
						else
						{
							IL_93:
							num2 = 8;
							this.OO.0O0O__..O_O0.OO_0Oo0O_..AddTotal(array3[0], array3[1], (AggregateRange)Conversions.ToInteger(array3[2]), (AggregateType)Conversions.ToInteger(array3[3]));
						}
						IL_BF:
						num2 = 9;
					}
					IL_D3:
					goto IL_14A;
					IL_D5:
					int num3 = num4 + 1;
					num4 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
					IL_10B:
					goto IL_13F;
					IL_10D:
					num4 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_11D:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_10D;
				}
				IL_13F:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_14A:
				if (num4 != 0)
				{
					ProjectData.ClearProjectError();
				}
			}
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06003038 RID: 12344 RVA: 0x001378CC File Offset: 0x00135ACC
		// (set) Token: 0x06003039 RID: 12345 RVA: 0x001378D9 File Offset: 0x00135AD9
		[DefaultValue("")]
		public string LoopParentCol
		{
			get
			{
				return this.OO.0O0O__..O00._00.;
			}
			set
			{
				this.OO.0O0O__..O00._00. = value;
			}
		}

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x0600303A RID: 12346 RVA: 0x001378E7 File Offset: 0x00135AE7
		// (set) Token: 0x0600303B RID: 12347 RVA: 0x001378F4 File Offset: 0x00135AF4
		[DefaultValue("")]
		public string LoopChildCol
		{
			get
			{
				return this.OO.0O0O__..O.oo_oOO_O.;
			}
			set
			{
				this.OO.0O0O__..O.oo_oOO_O. = value;
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x0600303C RID: 12348 RVA: 0x00137904 File Offset: 0x00135B04
		// (set) Token: 0x0600303D RID: 12349 RVA: 0x00137940 File Offset: 0x00135B40
		[DefaultValue("")]
		public string DuplicateColNames
		{
			get
			{
				string result;
				if (this.OO.0O0O__..o.OOOo. != null)
				{
					result = string.Join(",", this.OO.0O0O__..o.OOOo.);
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0)
				{
					List<string> list = new List<string>();
					list.AddRange(value.Split(new char[]
					{
						','
					}));
					this.OO.0O0O__..o.OOOo. = list;
				}
			}
		}

		// Token: 0x04001344 RID: 4932
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001345 RID: 4933
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001346 RID: 4934
		private string <<EMPTY_NAME>>;

		// Token: 0x04001347 RID: 4935
		private string <<EMPTY_NAME>>;

		// Token: 0x04001348 RID: 4936
		private string <<EMPTY_NAME>>;

		// Token: 0x04001349 RID: 4937
		private string <<EMPTY_NAME>>;

		// Token: 0x0400134A RID: 4938
		private int <<EMPTY_NAME>>;

		// Token: 0x0400134B RID: 4939
		private string <<EMPTY_NAME>>;

		// Token: 0x0400134C RID: 4940
		private string <<EMPTY_NAME>>;

		// Token: 0x0400134D RID: 4941
		private Font <<EMPTY_NAME>>;

		// Token: 0x0400134E RID: 4942
		private string <<EMPTY_NAME>>;

		// Token: 0x0400134F RID: 4943
		private string <<EMPTY_NAME>>;

		// Token: 0x04001350 RID: 4944
		private string <<EMPTY_NAME>>;

		// Token: 0x04001351 RID: 4945
		private string <<EMPTY_NAME>>;

		// Token: 0x04001352 RID: 4946
		private string <<EMPTY_NAME>>;

		// Token: 0x04001353 RID: 4947
		private string <<EMPTY_NAME>>;

		// Token: 0x04001354 RID: 4948
		private string <<EMPTY_NAME>>;

		// Token: 0x04001355 RID: 4949
		private string <<EMPTY_NAME>>;

		// Token: 0x04001356 RID: 4950
		private string <<EMPTY_NAME>>;
	}
}

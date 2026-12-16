using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200033B RID: 827
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TableProperty
	{
		// Token: 0x060031B7 RID: 12727 RVA: 0x00154FCC File Offset: 0x001531CC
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

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x060031B8 RID: 12728 RVA: 0x00155030 File Offset: 0x00153230
		// (set) Token: 0x060031B9 RID: 12729 RVA: 0x0015503D File Offset: 0x0015323D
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

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x060031BA RID: 12730 RVA: 0x00155046 File Offset: 0x00153246
		// (set) Token: 0x060031BB RID: 12731 RVA: 0x00155053 File Offset: 0x00153253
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

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x060031BC RID: 12732 RVA: 0x0015505C File Offset: 0x0015325C
		// (set) Token: 0x060031BD RID: 12733 RVA: 0x001550E5 File Offset: 0x001532E5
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

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x060031BE RID: 12734 RVA: 0x001550EE File Offset: 0x001532EE
		// (set) Token: 0x060031BF RID: 12735 RVA: 0x001550FB File Offset: 0x001532FB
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

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x060031C0 RID: 12736 RVA: 0x0015510C File Offset: 0x0015330C
		// (set) Token: 0x060031C1 RID: 12737 RVA: 0x0015519A File Offset: 0x0015339A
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

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x060031C2 RID: 12738 RVA: 0x001551A4 File Offset: 0x001533A4
		// (set) Token: 0x060031C3 RID: 12739 RVA: 0x00155244 File Offset: 0x00153444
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

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x060031C4 RID: 12740 RVA: 0x00155250 File Offset: 0x00153450
		// (set) Token: 0x060031C5 RID: 12741 RVA: 0x001552CA File Offset: 0x001534CA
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

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x060031C6 RID: 12742 RVA: 0x001552D3 File Offset: 0x001534D3
		// (set) Token: 0x060031C7 RID: 12743 RVA: 0x001552EA File Offset: 0x001534EA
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

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x060031C8 RID: 12744 RVA: 0x00155302 File Offset: 0x00153502
		// (set) Token: 0x060031C9 RID: 12745 RVA: 0x00155319 File Offset: 0x00153519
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

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x060031CA RID: 12746 RVA: 0x00155324 File Offset: 0x00153524
		// (set) Token: 0x060031CB RID: 12747 RVA: 0x00155358 File Offset: 0x00153558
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

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x060031CC RID: 12748 RVA: 0x00155364 File Offset: 0x00153564
		// (set) Token: 0x060031CD RID: 12749 RVA: 0x00155398 File Offset: 0x00153598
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

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x060031CE RID: 12750 RVA: 0x001553A4 File Offset: 0x001535A4
		// (set) Token: 0x060031CF RID: 12751 RVA: 0x00155440 File Offset: 0x00153640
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

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x060031D0 RID: 12752 RVA: 0x0015544C File Offset: 0x0015364C
		// (set) Token: 0x060031D1 RID: 12753 RVA: 0x001554E8 File Offset: 0x001536E8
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

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x060031D2 RID: 12754 RVA: 0x001554F4 File Offset: 0x001536F4
		// (set) Token: 0x060031D3 RID: 12755 RVA: 0x00155590 File Offset: 0x00153790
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

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x060031D4 RID: 12756 RVA: 0x0015559C File Offset: 0x0015379C
		// (set) Token: 0x060031D5 RID: 12757 RVA: 0x001555D0 File Offset: 0x001537D0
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

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x060031D6 RID: 12758 RVA: 0x001555DC File Offset: 0x001537DC
		// (set) Token: 0x060031D7 RID: 12759 RVA: 0x00155610 File Offset: 0x00153810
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

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x060031D8 RID: 12760 RVA: 0x0015561C File Offset: 0x0015381C
		// (set) Token: 0x060031D9 RID: 12761 RVA: 0x001556B8 File Offset: 0x001538B8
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

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060031DA RID: 12762 RVA: 0x001556C4 File Offset: 0x001538C4
		// (set) Token: 0x060031DB RID: 12763 RVA: 0x00155760 File Offset: 0x00153960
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

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060031DC RID: 12764 RVA: 0x0015576C File Offset: 0x0015396C
		// (set) Token: 0x060031DD RID: 12765 RVA: 0x001557EC File Offset: 0x001539EC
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

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x060031DE RID: 12766 RVA: 0x001557F5 File Offset: 0x001539F5
		// (set) Token: 0x060031DF RID: 12767 RVA: 0x00155802 File Offset: 0x00153A02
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

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x060031E0 RID: 12768 RVA: 0x00155810 File Offset: 0x00153A10
		// (set) Token: 0x060031E1 RID: 12769 RVA: 0x0015581D File Offset: 0x00153A1D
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

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x060031E2 RID: 12770 RVA: 0x0015582B File Offset: 0x00153A2B
		// (set) Token: 0x060031E3 RID: 12771 RVA: 0x00155838 File Offset: 0x00153A38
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

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x060031E4 RID: 12772 RVA: 0x00155848 File Offset: 0x00153A48
		// (set) Token: 0x060031E5 RID: 12773 RVA: 0x001558C4 File Offset: 0x00153AC4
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

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x060031E6 RID: 12774 RVA: 0x00155934 File Offset: 0x00153B34
		// (set) Token: 0x060031E7 RID: 12775 RVA: 0x00155941 File Offset: 0x00153B41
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

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x060031E8 RID: 12776 RVA: 0x0015594F File Offset: 0x00153B4F
		// (set) Token: 0x060031E9 RID: 12777 RVA: 0x0015595C File Offset: 0x00153B5C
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

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x060031EA RID: 12778 RVA: 0x0015596C File Offset: 0x00153B6C
		// (set) Token: 0x060031EB RID: 12779 RVA: 0x001559CC File Offset: 0x00153BCC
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

		// Token: 0x060031EC RID: 12780 RVA: 0x001559D8 File Offset: 0x00153BD8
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

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x060031ED RID: 12781 RVA: 0x001561E8 File Offset: 0x001543E8
		// (set) Token: 0x060031EE RID: 12782 RVA: 0x001561F5 File Offset: 0x001543F5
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

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x060031EF RID: 12783 RVA: 0x00156203 File Offset: 0x00154403
		// (set) Token: 0x060031F0 RID: 12784 RVA: 0x00156210 File Offset: 0x00154410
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

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x060031F1 RID: 12785 RVA: 0x0015621E File Offset: 0x0015441E
		// (set) Token: 0x060031F2 RID: 12786 RVA: 0x0015622B File Offset: 0x0015442B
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

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x060031F3 RID: 12787 RVA: 0x00156239 File Offset: 0x00154439
		// (set) Token: 0x060031F4 RID: 12788 RVA: 0x00156246 File Offset: 0x00154446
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

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x060031F5 RID: 12789 RVA: 0x00156254 File Offset: 0x00154454
		// (set) Token: 0x060031F6 RID: 12790 RVA: 0x00156261 File Offset: 0x00154461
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

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x060031F7 RID: 12791 RVA: 0x0015626F File Offset: 0x0015446F
		// (set) Token: 0x060031F8 RID: 12792 RVA: 0x0015627C File Offset: 0x0015447C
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

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x060031F9 RID: 12793 RVA: 0x0015628A File Offset: 0x0015448A
		// (set) Token: 0x060031FA RID: 12794 RVA: 0x00156297 File Offset: 0x00154497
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

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x060031FB RID: 12795 RVA: 0x001562A5 File Offset: 0x001544A5
		// (set) Token: 0x060031FC RID: 12796 RVA: 0x001562B2 File Offset: 0x001544B2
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

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x060031FD RID: 12797 RVA: 0x001562C0 File Offset: 0x001544C0
		// (set) Token: 0x060031FE RID: 12798 RVA: 0x001562CD File Offset: 0x001544CD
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

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x060031FF RID: 12799 RVA: 0x001562DB File Offset: 0x001544DB
		// (set) Token: 0x06003200 RID: 12800 RVA: 0x001562E8 File Offset: 0x001544E8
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

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06003201 RID: 12801 RVA: 0x001562F6 File Offset: 0x001544F6
		// (set) Token: 0x06003202 RID: 12802 RVA: 0x00156303 File Offset: 0x00154503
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

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06003203 RID: 12803 RVA: 0x00156311 File Offset: 0x00154511
		// (set) Token: 0x06003204 RID: 12804 RVA: 0x0015631E File Offset: 0x0015451E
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

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06003205 RID: 12805 RVA: 0x0015632C File Offset: 0x0015452C
		// (set) Token: 0x06003206 RID: 12806 RVA: 0x00156339 File Offset: 0x00154539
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

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06003207 RID: 12807 RVA: 0x00156347 File Offset: 0x00154547
		// (set) Token: 0x06003208 RID: 12808 RVA: 0x00156354 File Offset: 0x00154554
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

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06003209 RID: 12809 RVA: 0x00156362 File Offset: 0x00154562
		// (set) Token: 0x0600320A RID: 12810 RVA: 0x0015636F File Offset: 0x0015456F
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

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x0600320B RID: 12811 RVA: 0x0015637D File Offset: 0x0015457D
		// (set) Token: 0x0600320C RID: 12812 RVA: 0x0015638A File Offset: 0x0015458A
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

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x0600320D RID: 12813 RVA: 0x00156398 File Offset: 0x00154598
		// (set) Token: 0x0600320E RID: 12814 RVA: 0x001563A5 File Offset: 0x001545A5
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

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x0600320F RID: 12815 RVA: 0x001563B3 File Offset: 0x001545B3
		// (set) Token: 0x06003210 RID: 12816 RVA: 0x001563C0 File Offset: 0x001545C0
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

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06003211 RID: 12817 RVA: 0x001563CE File Offset: 0x001545CE
		// (set) Token: 0x06003212 RID: 12818 RVA: 0x001563DB File Offset: 0x001545DB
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

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06003213 RID: 12819 RVA: 0x001563E9 File Offset: 0x001545E9
		// (set) Token: 0x06003214 RID: 12820 RVA: 0x001563F6 File Offset: 0x001545F6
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

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06003215 RID: 12821 RVA: 0x00156404 File Offset: 0x00154604
		// (set) Token: 0x06003216 RID: 12822 RVA: 0x00156416 File Offset: 0x00154616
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

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06003217 RID: 12823 RVA: 0x00156446 File Offset: 0x00154646
		// (set) Token: 0x06003218 RID: 12824 RVA: 0x00156453 File Offset: 0x00154653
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

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06003219 RID: 12825 RVA: 0x00156461 File Offset: 0x00154661
		// (set) Token: 0x0600321A RID: 12826 RVA: 0x0015646E File Offset: 0x0015466E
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

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x0600321B RID: 12827 RVA: 0x0015647C File Offset: 0x0015467C
		// (set) Token: 0x0600321C RID: 12828 RVA: 0x00156489 File Offset: 0x00154689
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

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x0600321D RID: 12829 RVA: 0x00156497 File Offset: 0x00154697
		// (set) Token: 0x0600321E RID: 12830 RVA: 0x001564A4 File Offset: 0x001546A4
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

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x0600321F RID: 12831 RVA: 0x001564B2 File Offset: 0x001546B2
		// (set) Token: 0x06003220 RID: 12832 RVA: 0x001564BF File Offset: 0x001546BF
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

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06003221 RID: 12833 RVA: 0x001564CD File Offset: 0x001546CD
		// (set) Token: 0x06003222 RID: 12834 RVA: 0x001564DA File Offset: 0x001546DA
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

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06003223 RID: 12835 RVA: 0x001564E8 File Offset: 0x001546E8
		// (set) Token: 0x06003224 RID: 12836 RVA: 0x001564F5 File Offset: 0x001546F5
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

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06003225 RID: 12837 RVA: 0x00156503 File Offset: 0x00154703
		// (set) Token: 0x06003226 RID: 12838 RVA: 0x00156510 File Offset: 0x00154710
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

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06003227 RID: 12839 RVA: 0x0015651E File Offset: 0x0015471E
		// (set) Token: 0x06003228 RID: 12840 RVA: 0x0015652B File Offset: 0x0015472B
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

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06003229 RID: 12841 RVA: 0x00156539 File Offset: 0x00154739
		// (set) Token: 0x0600322A RID: 12842 RVA: 0x00156546 File Offset: 0x00154746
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

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x0600322B RID: 12843 RVA: 0x00156554 File Offset: 0x00154754
		// (set) Token: 0x0600322C RID: 12844 RVA: 0x00156561 File Offset: 0x00154761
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

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x0600322D RID: 12845 RVA: 0x0015656F File Offset: 0x0015476F
		// (set) Token: 0x0600322E RID: 12846 RVA: 0x0015657C File Offset: 0x0015477C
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

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x0600322F RID: 12847 RVA: 0x0015658A File Offset: 0x0015478A
		// (set) Token: 0x06003230 RID: 12848 RVA: 0x00156597 File Offset: 0x00154797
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

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06003231 RID: 12849 RVA: 0x001565A5 File Offset: 0x001547A5
		// (set) Token: 0x06003232 RID: 12850 RVA: 0x001565B2 File Offset: 0x001547B2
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

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06003233 RID: 12851 RVA: 0x001565C0 File Offset: 0x001547C0
		// (set) Token: 0x06003234 RID: 12852 RVA: 0x001565CD File Offset: 0x001547CD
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

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06003235 RID: 12853 RVA: 0x001565DB File Offset: 0x001547DB
		// (set) Token: 0x06003236 RID: 12854 RVA: 0x001565E8 File Offset: 0x001547E8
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

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06003237 RID: 12855 RVA: 0x001565F6 File Offset: 0x001547F6
		// (set) Token: 0x06003238 RID: 12856 RVA: 0x00156603 File Offset: 0x00154803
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

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06003239 RID: 12857 RVA: 0x00156611 File Offset: 0x00154811
		// (set) Token: 0x0600323A RID: 12858 RVA: 0x0015661E File Offset: 0x0015481E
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

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x0600323B RID: 12859 RVA: 0x0015662C File Offset: 0x0015482C
		// (set) Token: 0x0600323C RID: 12860 RVA: 0x00156639 File Offset: 0x00154839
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

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x0600323D RID: 12861 RVA: 0x00156647 File Offset: 0x00154847
		// (set) Token: 0x0600323E RID: 12862 RVA: 0x00156654 File Offset: 0x00154854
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

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x0600323F RID: 12863 RVA: 0x00156662 File Offset: 0x00154862
		// (set) Token: 0x06003240 RID: 12864 RVA: 0x0015666F File Offset: 0x0015486F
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

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06003241 RID: 12865 RVA: 0x0015667D File Offset: 0x0015487D
		// (set) Token: 0x06003242 RID: 12866 RVA: 0x0015668F File Offset: 0x0015488F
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

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06003243 RID: 12867 RVA: 0x001566A4 File Offset: 0x001548A4
		// (set) Token: 0x06003244 RID: 12868 RVA: 0x001566F4 File Offset: 0x001548F4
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

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06003245 RID: 12869 RVA: 0x00156718 File Offset: 0x00154918
		// (set) Token: 0x06003246 RID: 12870 RVA: 0x00156768 File Offset: 0x00154968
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

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06003247 RID: 12871 RVA: 0x0015678C File Offset: 0x0015498C
		// (set) Token: 0x06003248 RID: 12872 RVA: 0x001567DC File Offset: 0x001549DC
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

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06003249 RID: 12873 RVA: 0x00156800 File Offset: 0x00154A00
		// (set) Token: 0x0600324A RID: 12874 RVA: 0x001568AC File Offset: 0x00154AAC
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

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x0600324B RID: 12875 RVA: 0x00156988 File Offset: 0x00154B88
		// (set) Token: 0x0600324C RID: 12876 RVA: 0x00156A34 File Offset: 0x00154C34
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

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x0600324D RID: 12877 RVA: 0x00156B10 File Offset: 0x00154D10
		// (set) Token: 0x0600324E RID: 12878 RVA: 0x00156B60 File Offset: 0x00154D60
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

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x0600324F RID: 12879 RVA: 0x00156B84 File Offset: 0x00154D84
		// (set) Token: 0x06003250 RID: 12880 RVA: 0x00156BD4 File Offset: 0x00154DD4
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

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06003251 RID: 12881 RVA: 0x00156BF8 File Offset: 0x00154DF8
		// (set) Token: 0x06003252 RID: 12882 RVA: 0x00156C0A File Offset: 0x00154E0A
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

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06003253 RID: 12883 RVA: 0x00156C1D File Offset: 0x00154E1D
		// (set) Token: 0x06003254 RID: 12884 RVA: 0x00156C2F File Offset: 0x00154E2F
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

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06003255 RID: 12885 RVA: 0x00156C44 File Offset: 0x00154E44
		// (set) Token: 0x06003256 RID: 12886 RVA: 0x00156D48 File Offset: 0x00154F48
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

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06003257 RID: 12887 RVA: 0x00156EC4 File Offset: 0x001550C4
		// (set) Token: 0x06003258 RID: 12888 RVA: 0x00156ED1 File Offset: 0x001550D1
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

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06003259 RID: 12889 RVA: 0x00156EDF File Offset: 0x001550DF
		// (set) Token: 0x0600325A RID: 12890 RVA: 0x00156EEC File Offset: 0x001550EC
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

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x0600325B RID: 12891 RVA: 0x00156EFC File Offset: 0x001550FC
		// (set) Token: 0x0600325C RID: 12892 RVA: 0x00156F38 File Offset: 0x00155138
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

		// Token: 0x04001414 RID: 5140
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001415 RID: 5141
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001416 RID: 5142
		private string <<EMPTY_NAME>>;

		// Token: 0x04001417 RID: 5143
		private string <<EMPTY_NAME>>;

		// Token: 0x04001418 RID: 5144
		private string <<EMPTY_NAME>>;

		// Token: 0x04001419 RID: 5145
		private string <<EMPTY_NAME>>;

		// Token: 0x0400141A RID: 5146
		private int <<EMPTY_NAME>>;

		// Token: 0x0400141B RID: 5147
		private string <<EMPTY_NAME>>;

		// Token: 0x0400141C RID: 5148
		private string <<EMPTY_NAME>>;

		// Token: 0x0400141D RID: 5149
		private Font <<EMPTY_NAME>>;

		// Token: 0x0400141E RID: 5150
		private string <<EMPTY_NAME>>;

		// Token: 0x0400141F RID: 5151
		private string <<EMPTY_NAME>>;

		// Token: 0x04001420 RID: 5152
		private string <<EMPTY_NAME>>;

		// Token: 0x04001421 RID: 5153
		private string <<EMPTY_NAME>>;

		// Token: 0x04001422 RID: 5154
		private string <<EMPTY_NAME>>;

		// Token: 0x04001423 RID: 5155
		private string <<EMPTY_NAME>>;

		// Token: 0x04001424 RID: 5156
		private string <<EMPTY_NAME>>;

		// Token: 0x04001425 RID: 5157
		private string <<EMPTY_NAME>>;

		// Token: 0x04001426 RID: 5158
		private string <<EMPTY_NAME>>;
	}
}

using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200033C RID: 828
	internal class TableViewProperty
	{
		// Token: 0x0600325D RID: 12893 RVA: 0x00156F80 File Offset: 0x00155180
		public TableViewProperty(Table A_0)
		{
			this.OO.0O0O__. = "";
			this.O.OOoo0_. = "";
			this.o.0ooo0. = "";
			this.O.O_O_Oo_. = "";
			this.OooO0_0.O. = "";
			this.o.0OO_oOooOo. = "";
			this.O_o00._0. = "";
			this.o000O.00____. = "";
			this.O.0Oo__. = A_0;
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x0600325E RID: 12894 RVA: 0x00156FF2 File Offset: 0x001551F2
		// (set) Token: 0x0600325F RID: 12895 RVA: 0x00156FFA File Offset: 0x001551FA
		public TableViewSettingEnum ViewSetting
		{
			get
			{
				return this.O.0Oo__.;
			}
			set
			{
				this.O.0Oo__. = value;
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06003260 RID: 12896 RVA: 0x00157004 File Offset: 0x00155204
		// (set) Token: 0x06003261 RID: 12897 RVA: 0x00157036 File Offset: 0x00155236
		public string Sort
		{
			get
			{
				string result;
				if ((this.ViewSetting & TableViewSettingEnum.Sort) == TableViewSettingEnum.Sort)
				{
					result = this.O.0Oo__..View.o_O0_O._OOO.();
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				this.O_o00._0. = value;
			}
		}

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06003262 RID: 12898 RVA: 0x00157040 File Offset: 0x00155240
		// (set) Token: 0x06003263 RID: 12899 RVA: 0x00157072 File Offset: 0x00155272
		public string Filter
		{
			get
			{
				string result;
				if ((this.ViewSetting & TableViewSettingEnum.Filter) == TableViewSettingEnum.Filter)
				{
					result = this.O.0Oo__..View.get_Filter();
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				this.o000O.00____. = value;
			}
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06003264 RID: 12900 RVA: 0x0015707C File Offset: 0x0015527C
		// (set) Token: 0x06003265 RID: 12901 RVA: 0x00157115 File Offset: 0x00155315
		public string RowHeight
		{
			get
			{
				string result;
				if ((this.ViewSetting & TableViewSettingEnum.RowHeight) == TableViewSettingEnum.RowHeight)
				{
					string text = this.O.0Oo__..foxGrid.Rows.DefaultSize.ToString();
					int num = this.O.0Oo__..foxGrid.Rows.Fixed - 1;
					for (int i = 0; i <= num; i++)
					{
						text = text + "\t" + Conversions.ToString(this.O.0Oo__..foxGrid.Rows[i].Height);
					}
					result = text;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				this.O.O_O_Oo_. = value;
			}
		}

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06003266 RID: 12902 RVA: 0x00157120 File Offset: 0x00155320
		// (set) Token: 0x06003267 RID: 12903 RVA: 0x001571A9 File Offset: 0x001553A9
		public string ColumnString
		{
			get
			{
				string text = "";
				int @fixed = this.O.0Oo__..foxGrid.Cols.Fixed;
				int num = this.O.0Oo__..foxGrid.Cols.Count - 1;
				for (int i = @fixed; i <= num; i++)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += "\t";
					}
					text += this.O.0Oo__..foxGrid.Cols[i].Name;
				}
				return text;
			}
			set
			{
				this.OO.0O0O__. = value;
			}
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x001571B4 File Offset: 0x001553B4
		// (set) Token: 0x06003269 RID: 12905 RVA: 0x00157242 File Offset: 0x00155442
		public string ColumnWidth
		{
			get
			{
				string text = "";
				int @fixed = this.O.0Oo__..foxGrid.Cols.Fixed;
				int num = this.O.0Oo__..foxGrid.Cols.Count - 1;
				for (int i = @fixed; i <= num; i++)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += "\t";
					}
					text += Conversions.ToString(this.O.0Oo__..foxGrid.Cols[i].Width);
				}
				return text;
			}
			set
			{
				this.O.OOoo0_. = value;
			}
		}

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x0600326A RID: 12906 RVA: 0x0015724C File Offset: 0x0015544C
		// (set) Token: 0x0600326B RID: 12907 RVA: 0x001572EC File Offset: 0x001554EC
		public string ColumnVisible
		{
			get
			{
				string text = "";
				int @fixed = this.O.0Oo__..foxGrid.Cols.Fixed;
				int num = this.O.0Oo__..foxGrid.Cols.Count - 1;
				for (int i = @fixed; i <= num; i++)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += "\t";
					}
					if (this.O.0Oo__..foxGrid.Cols[i].Visible)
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
				this.o.0ooo0. = value;
			}
		}

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x0600326C RID: 12908 RVA: 0x001572F8 File Offset: 0x001554F8
		// (set) Token: 0x0600326D RID: 12909 RVA: 0x0015738C File Offset: 0x0015558C
		public string Groups
		{
			get
			{
				string result;
				if ((this.ViewSetting & TableViewSettingEnum.Subtotal) == TableViewSettingEnum.Subtotal)
				{
					string text = "";
					try
					{
						foreach (SubtotalGroup a_ in this.O.0Oo__..SubtotalGroups)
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
					result = text;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				this.OooO0_0.O. = value;
			}
		}

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x0600326E RID: 12910 RVA: 0x00157395 File Offset: 0x00155595
		// (set) Token: 0x0600326F RID: 12911 RVA: 0x001573A2 File Offset: 0x001555A2
		public bool GroupAboveData
		{
			get
			{
				return this.O.0Oo__..GroupAboveData;
			}
			set
			{
				this.Ooo__O_0.OO_oo. = value;
			}
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06003270 RID: 12912 RVA: 0x001573AB File Offset: 0x001555AB
		// (set) Token: 0x06003271 RID: 12913 RVA: 0x001573B8 File Offset: 0x001555B8
		public bool TreeVisible
		{
			get
			{
				return this.O.0Oo__..TreeVisible;
			}
			set
			{
				this.O0__.o0O0. = value;
			}
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06003272 RID: 12914 RVA: 0x001573C1 File Offset: 0x001555C1
		// (set) Token: 0x06003273 RID: 12915 RVA: 0x001573CE File Offset: 0x001555CE
		public bool Subtotal
		{
			get
			{
				return this.O.0Oo__..IsSubtotal;
			}
			set
			{
				this.o0o.oOOOO_O_OO. = value;
			}
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06003274 RID: 12916 RVA: 0x001573D8 File Offset: 0x001555D8
		// (set) Token: 0x06003275 RID: 12917 RVA: 0x00157468 File Offset: 0x00155668
		public string MergeCols
		{
			get
			{
				string result;
				if ((this.ViewSetting & TableViewSettingEnum.Merge) == TableViewSettingEnum.Merge)
				{
					string text = "";
					try
					{
						foreach (string str in this.O.0Oo__..MergeCols)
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
					result = text;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				this.O0_00.O00o0. = value;
			}
		}

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06003276 RID: 12918 RVA: 0x00157474 File Offset: 0x00155674
		// (set) Token: 0x06003277 RID: 12919 RVA: 0x001574A1 File Offset: 0x001556A1
		public string MergeSort
		{
			get
			{
				string result;
				if ((this.ViewSetting & TableViewSettingEnum.Merge) == TableViewSettingEnum.Merge)
				{
					result = this.O.0Oo__..MergeSort;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				this.O._o_O_o. = value;
			}
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06003278 RID: 12920 RVA: 0x001574AA File Offset: 0x001556AA
		// (set) Token: 0x06003279 RID: 12921 RVA: 0x001574B7 File Offset: 0x001556B7
		public MergeModeEnum MergeMode
		{
			get
			{
				return this.O.0Oo__..MergeMode;
			}
			set
			{
				this.Ooo__O_0.OO_oo. = value;
			}
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x0600327A RID: 12922 RVA: 0x001574C0 File Offset: 0x001556C0
		// (set) Token: 0x0600327B RID: 12923 RVA: 0x001574CD File Offset: 0x001556CD
		public bool AllowMerge
		{
			get
			{
				return this.O.0Oo__..AllowMerge;
			}
			set
			{
				this.O0_o.0. = value;
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x0600327C RID: 12924 RVA: 0x001574D8 File Offset: 0x001556D8
		// (set) Token: 0x0600327D RID: 12925 RVA: 0x0015754C File Offset: 0x0015574C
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
				string result;
				if ((this.ViewSetting & TableViewSettingEnum.PrintInfo) == TableViewSettingEnum.PrintInfo)
				{
					result = O__OO0__O.O.__.(this.O.0Oo__..PrintInfo, false, '\n', false);
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				this.o.0OO_oOooOo. = value;
			}
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x00157558 File Offset: 0x00155758
		internal void Restore()
		{
			if (Operators.CompareString(this.OO.0O0O__., "", true) > 0 && Operators.CompareString(this.O.OOoo0_., "", true) > 0 && Operators.CompareString(this.o.0ooo0., "", true) > 0)
			{
				string[] array = this.OO.0O0O__..Split(new char[]
				{
					'\t'
				}, StringSplitOptions.RemoveEmptyEntries);
				string[] array2 = this.O.OOoo0_..Split(new char[]
				{
					'\t'
				}, StringSplitOptions.RemoveEmptyEntries);
				string[] array3 = this.o.0ooo0..Split(new char[]
				{
					'\t'
				}, StringSplitOptions.RemoveEmptyEntries);
				int num = this.O.0Oo__..foxGrid.Cols.Fixed;
				int num2 = array.Length - 1;
				for (int i = 0; i <= num2; i++)
				{
					if (this.O.0Oo__..foxGrid.Cols.Contains(array[i]))
					{
						if ((this.ViewSetting & TableViewSettingEnum.ColWidth) == TableViewSettingEnum.ColWidth)
						{
							this.O.0Oo__..foxGrid.Cols[array[i]].Width = Convert.ToInt32(array2[i]);
						}
						if ((this.ViewSetting & TableViewSettingEnum.ColPosition) == TableViewSettingEnum.ColPosition)
						{
							this.O.0Oo__..foxGrid.Cols[array[i]].Move(num);
						}
						if ((this.ViewSetting & TableViewSettingEnum.ColVisible) == TableViewSettingEnum.ColVisible)
						{
							if (Convert.ToInt32(array3[i]) == 1)
							{
								this.O.0Oo__..foxGrid.Cols[array[i]].Visible = true;
							}
							else
							{
								this.O.0Oo__..foxGrid.Cols[array[i]].Visible = false;
							}
						}
						num++;
					}
				}
			}
			if ((this.ViewSetting & TableViewSettingEnum.RowHeight) == TableViewSettingEnum.RowHeight && Operators.CompareString(this.O.O_O_Oo_., "", true) > 0)
			{
				string[] array4 = this.O.O_O_Oo_..Split(new char[]
				{
					'\t'
				});
				this.O.0Oo__..foxGrid.Rows.DefaultSize = Convert.ToInt32(array4[0]);
				int num3 = Math.Min(array4.Length - 1, this.O.0Oo__..foxGrid.Rows.Fixed);
				for (int j = 1; j <= num3; j++)
				{
					this.O.0Oo__..foxGrid.Rows[j - 1].Height = Convert.ToInt32(array4[j]);
				}
			}
			if ((this.ViewSetting & TableViewSettingEnum.Sort) == TableViewSettingEnum.Sort)
			{
				this.O.0Oo__..Sort = this.O_o00._0.;
			}
			if ((this.ViewSetting & TableViewSettingEnum.Filter) == TableViewSettingEnum.Filter)
			{
				this.O.0Oo__..Filter = this.o000O.00____.;
			}
			if ((this.ViewSetting & TableViewSettingEnum.Merge) == TableViewSettingEnum.Merge && Operators.CompareString(this.O0_00.O00o0., "", true) > 0)
			{
				string[] array5 = this.O0_00.O00o0..Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				this.O.0Oo__..MergeCols.Clear();
				foreach (string item in array5)
				{
					this.O.0Oo__..MergeCols.Add(item);
				}
				this.O.0Oo__..MergeMode = this.Ooo__O_0.OO_oo.;
				this.O.0Oo__..MergeSort = this.O._o_O_o.;
				this.O.0Oo__..AllowMerge = this.O0_o.0.;
			}
			if ((this.ViewSetting & TableViewSettingEnum.Subtotal) == TableViewSettingEnum.Subtotal)
			{
				string[] array7 = this.OooO0_0.O..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				this.O.0Oo__..SubtotalGroups.Clear();
				this.O.0Oo__..GroupAboveData = this.Ooo__O_0.OO_oo.;
				this.O.0Oo__..TreeVisible = this.O0__.o0O0.;
				foreach (string a_ in array7)
				{
					SubtotalGroup subtotalGroup = new SubtotalGroup();
					O__OO0__O.oO_OO0.OOoOO.(subtotalGroup, a_, '\n');
					this.O.0Oo__..SubtotalGroups.Add(subtotalGroup);
				}
				if (this.O.0Oo__..SubtotalGroups.Count > 0 | this.o0o.oOOOO_O_OO.)
				{
					this.O.0Oo__..Subtotal(false);
				}
				else if (this.O.0Oo__..IsSubtotal)
				{
					this.O.0Oo__..ClearSubtotal();
				}
			}
			if ((this.ViewSetting & TableViewSettingEnum.PrintInfo) == TableViewSettingEnum.PrintInfo && Operators.CompareString(this.o.0OO_oOooOo., "", true) > 0)
			{
				this.O.0Oo__..PrintInfo = new PrintInfo(this.O.0Oo__.);
				O__OO0__O.oO_OO0.OOoOO.(this.O.0Oo__..PrintInfo, this.o.0OO_oOooOo., '\n');
				if (OO_00oOO.CurrentTable == this.O.0Oo__.)
				{
					OO_00oOO.Vars["SysUpdatePrintInfo"] = true;
				}
			}
		}

		// Token: 0x04001427 RID: 5159
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001428 RID: 5160
		private TableViewSettingEnum <<EMPTY_NAME>>;

		// Token: 0x04001429 RID: 5161
		private string <<EMPTY_NAME>>;

		// Token: 0x0400142A RID: 5162
		private string <<EMPTY_NAME>>;

		// Token: 0x0400142B RID: 5163
		private string <<EMPTY_NAME>>;

		// Token: 0x0400142C RID: 5164
		private string <<EMPTY_NAME>>;

		// Token: 0x0400142D RID: 5165
		private string <<EMPTY_NAME>>;

		// Token: 0x0400142E RID: 5166
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400142F RID: 5167
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001430 RID: 5168
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001431 RID: 5169
		private string <<EMPTY_NAME>>;

		// Token: 0x04001432 RID: 5170
		private string <<EMPTY_NAME>>;

		// Token: 0x04001433 RID: 5171
		private MergeModeEnum <<EMPTY_NAME>>;

		// Token: 0x04001434 RID: 5172
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001435 RID: 5173
		private string <<EMPTY_NAME>>;

		// Token: 0x04001436 RID: 5174
		private string <<EMPTY_NAME>>;

		// Token: 0x04001437 RID: 5175
		private string <<EMPTY_NAME>>;
	}
}

using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200032D RID: 813
	internal class TableViewProperty
	{
		// Token: 0x0600303E RID: 12350 RVA: 0x00137988 File Offset: 0x00135B88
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

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x0600303F RID: 12351 RVA: 0x001379FA File Offset: 0x00135BFA
		// (set) Token: 0x06003040 RID: 12352 RVA: 0x00137A02 File Offset: 0x00135C02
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

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06003041 RID: 12353 RVA: 0x00137A0C File Offset: 0x00135C0C
		// (set) Token: 0x06003042 RID: 12354 RVA: 0x00137A3E File Offset: 0x00135C3E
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

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x00137A48 File Offset: 0x00135C48
		// (set) Token: 0x06003044 RID: 12356 RVA: 0x00137A7A File Offset: 0x00135C7A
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

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06003045 RID: 12357 RVA: 0x00137A84 File Offset: 0x00135C84
		// (set) Token: 0x06003046 RID: 12358 RVA: 0x00137B1D File Offset: 0x00135D1D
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

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06003047 RID: 12359 RVA: 0x00137B28 File Offset: 0x00135D28
		// (set) Token: 0x06003048 RID: 12360 RVA: 0x00137BB1 File Offset: 0x00135DB1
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

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06003049 RID: 12361 RVA: 0x00137BBC File Offset: 0x00135DBC
		// (set) Token: 0x0600304A RID: 12362 RVA: 0x00137C4A File Offset: 0x00135E4A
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

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x0600304B RID: 12363 RVA: 0x00137C54 File Offset: 0x00135E54
		// (set) Token: 0x0600304C RID: 12364 RVA: 0x00137CF4 File Offset: 0x00135EF4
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

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x0600304D RID: 12365 RVA: 0x00137D00 File Offset: 0x00135F00
		// (set) Token: 0x0600304E RID: 12366 RVA: 0x00137D94 File Offset: 0x00135F94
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

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x0600304F RID: 12367 RVA: 0x00137D9D File Offset: 0x00135F9D
		// (set) Token: 0x06003050 RID: 12368 RVA: 0x00137DAA File Offset: 0x00135FAA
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

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06003051 RID: 12369 RVA: 0x00137DB3 File Offset: 0x00135FB3
		// (set) Token: 0x06003052 RID: 12370 RVA: 0x00137DC0 File Offset: 0x00135FC0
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

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06003053 RID: 12371 RVA: 0x00137DC9 File Offset: 0x00135FC9
		// (set) Token: 0x06003054 RID: 12372 RVA: 0x00137DD6 File Offset: 0x00135FD6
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

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06003055 RID: 12373 RVA: 0x00137DE0 File Offset: 0x00135FE0
		// (set) Token: 0x06003056 RID: 12374 RVA: 0x00137E70 File Offset: 0x00136070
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

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06003057 RID: 12375 RVA: 0x00137E7C File Offset: 0x0013607C
		// (set) Token: 0x06003058 RID: 12376 RVA: 0x00137EA9 File Offset: 0x001360A9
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

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06003059 RID: 12377 RVA: 0x00137EB2 File Offset: 0x001360B2
		// (set) Token: 0x0600305A RID: 12378 RVA: 0x00137EBF File Offset: 0x001360BF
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

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x00137EC8 File Offset: 0x001360C8
		// (set) Token: 0x0600305C RID: 12380 RVA: 0x00137ED5 File Offset: 0x001360D5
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

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x0600305D RID: 12381 RVA: 0x00137EE0 File Offset: 0x001360E0
		// (set) Token: 0x0600305E RID: 12382 RVA: 0x00137F54 File Offset: 0x00136154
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

		// Token: 0x0600305F RID: 12383 RVA: 0x00137F60 File Offset: 0x00136160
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

		// Token: 0x04001357 RID: 4951
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001358 RID: 4952
		private TableViewSettingEnum <<EMPTY_NAME>>;

		// Token: 0x04001359 RID: 4953
		private string <<EMPTY_NAME>>;

		// Token: 0x0400135A RID: 4954
		private string <<EMPTY_NAME>>;

		// Token: 0x0400135B RID: 4955
		private string <<EMPTY_NAME>>;

		// Token: 0x0400135C RID: 4956
		private string <<EMPTY_NAME>>;

		// Token: 0x0400135D RID: 4957
		private string <<EMPTY_NAME>>;

		// Token: 0x0400135E RID: 4958
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400135F RID: 4959
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001360 RID: 4960
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001361 RID: 4961
		private string <<EMPTY_NAME>>;

		// Token: 0x04001362 RID: 4962
		private string <<EMPTY_NAME>>;

		// Token: 0x04001363 RID: 4963
		private MergeModeEnum <<EMPTY_NAME>>;

		// Token: 0x04001364 RID: 4964
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001365 RID: 4965
		private string <<EMPTY_NAME>>;

		// Token: 0x04001366 RID: 4966
		private string <<EMPTY_NAME>>;

		// Token: 0x04001367 RID: 4967
		private string <<EMPTY_NAME>>;
	}
}

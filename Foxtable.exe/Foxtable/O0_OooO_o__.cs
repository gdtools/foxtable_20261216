using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000244 RID: 580
	internal class O0_OooO_o__ : C1FlexGrid
	{
		// Token: 0x06001BB3 RID: 7091 RVA: 0x000C1461 File Offset: 0x000BF661
		[CompilerGenerated]
		internal virtual DataTable <<EMPTY_NAME>>()
		{
			return this.o0O.0oo0.;
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x000C146C File Offset: 0x000BF66C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(DataTable A_0)
		{
			DataColumnChangeEventHandler value = new DataColumnChangeEventHandler(this.oo0.0O0O_o_.);
			DataRowChangeEventHandler value2 = new DataRowChangeEventHandler(this.oo0.0O0O_o_.);
			DataTable dataTable = this.o0O.0oo0.;
			if (dataTable != null)
			{
				dataTable.ColumnChanged -= value;
				dataTable.RowChanged -= value2;
			}
			this.o0O.0oo0. = A_0;
			dataTable = this.o0O.0oo0.;
			if (dataTable != null)
			{
				dataTable.ColumnChanged += value;
				dataTable.RowChanged += value2;
			}
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x000C14CA File Offset: 0x000BF6CA
		[CompilerGenerated]
		internal virtual OOOoO__0_o0 <<EMPTY_NAME>>()
		{
			return this.o0O.0oo0.;
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x000C14D4 File Offset: 0x000BF6D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(OOOoO__0_o0 A_0)
		{
			EventHandler value = new EventHandler(this.Oo_0_.O00.);
			OOOoO__0_o0 ooooO__0_o = this.o0O.0oo0.;
			if (ooooO__0_o != null)
			{
				ooooO__0_o.CurrentChanged -= value;
			}
			this.o0O.0oo0. = A_0;
			ooooO__0_o = this.o0O.0oo0.;
			if (ooooO__0_o != null)
			{
				ooooO__0_o.CurrentChanged += value;
			}
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x000C1518 File Offset: 0x000BF718
		public O0_OooO_o__()
		{
			base.AfterEdit += this.oo0__o0.00O.;
			base.BeforeEdit += this.OoO_O00o_0._.;
			base.CellButtonClick += this.O.oOO___OoO0_0.;
			base.ChangeEdit += this.o0_.0ooo_.;
			base.KeyDown += this.O_oO00.0.;
			base.KeyDownEdit += this.OO0._O0__.;
			base.KeyPressEdit += this.O_oO00.0.;
			base.KeyUpEdit += this.O_oO00.0.;
			base.OwnerDrawCell += this.O_oO00.0.;
			base.SetupEditor += this.OO0._O0__.;
			base.StartEdit += this.O_oO00.0.;
			base.ValidateEdit += this.O_oO00.0.;
			base.PreviewKeyDown += this.O_oO00.0.;
			this.o0O.0oo0. = new List<string>();
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x000C1620 File Offset: 0x000BF820
		public O0_OooO_o__(Table A_0, string A_1, bool A_2, bool A_3 = false)
		{
			base.AfterEdit += this.oo0__o0.00O.;
			base.BeforeEdit += this.OoO_O00o_0._.;
			base.CellButtonClick += this.O.oOO___OoO0_0.;
			base.ChangeEdit += this.o0_.0ooo_.;
			base.KeyDown += this.O_oO00.0.;
			base.KeyDownEdit += this.OO0._O0__.;
			base.KeyPressEdit += this.O_oO00.0.;
			base.KeyUpEdit += this.O_oO00.0.;
			base.OwnerDrawCell += this.O_oO00.0.;
			base.SetupEditor += this.OO0._O0__.;
			base.StartEdit += this.O_oO00.0.;
			base.ValidateEdit += this.O_oO00.0.;
			base.PreviewKeyDown += this.O_oO00.0.;
			this.o0O.0oo0. = new List<string>();
			this.o0O.0oo0. = A_0;
			if (Operators.CompareString(A_1, "", true) > 0)
			{
				this.o0O.0oo0..AddRange(A_1.Split(new char[]
				{
					','
				}));
			}
			this.o0O.0oo0. = A_2;
			this.o._OO_. = A_3;
			this.oo0.O_oOo.();
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x000C1770 File Offset: 0x000BF970
		internal void <<EMPTY_NAME>>()
		{
			if (this.o0O.0oo0. == null)
			{
				base.VisualStyle = C1.Win.C1FlexGrid.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					this
				});
				base.Enabled = false;
				this.o0O.0oo0.(null);
				this.o0O.0oo0.(null);
				return;
			}
			base.Enabled = true;
			this.o0O.0oo0.(this.o0O.0oo0..View);
			this.o0O.0oo0.(this.o0O.0oo0..DataTable.BaseTable);
			base.VisualStyle = C1.Win.C1FlexGrid.VisualStyle.Custom;
			Main.O0.oOO00..O_00_ooO_o_.O.(Main.O0.oOO00..o0_O._oO00_0O.(this.o0O.0oo0..Grid), new object[]
			{
				this
			});
			if (this.o._OO_.)
			{
				this.Font = this.o0O.0oo0..Grid.Font;
			}
			base.Styles.Alternate.Clear();
			if (this.o._OO_.)
			{
				this.Font = this.o0O.0oo0..Grid.Font;
			}
			base.Cols.Count = 2;
			base.Cols.Fixed = 1;
			base.Rows.Fixed = 0;
			base.Rows.Count = 0;
			base.ExtendLastCol = true;
			List<string> list = new List<string>();
			if (this.o0O.0oo0..Count > 0)
			{
				list.AddRange(this.o0O.0oo0.);
			}
			else
			{
				try
				{
					foreach (Col col in this.o0O.0oo0..Cols)
					{
						list.Add(col.Name);
					}
				}
				finally
				{
					IEnumerator<Col> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
			try
			{
				foreach (string a_ in list)
				{
					Col col2 = this.o0O.0oo0..Cols[a_];
					if (this.o0O.0oo0..Count == 0 || (this.o0O.0oo0..Contains(col2.Name) && this.o0O.0oo0.) || (!this.o0O.0oo0..Contains(col2.Name) && !this.o0O.0oo0.))
					{
						base.AddItem(col2.ShortCaption);
						base.Rows[base.Rows.Count - 1].UserData = col2.Name;
						if (this.o0O.0oo0..Count == 0)
						{
							base.Rows[base.Rows.Count - 1].Visible = col2.ShowInRecordGrid;
						}
						base.Rows[base.Rows.Count - 1].Height = base.Rows.DefaultSize * col2.RecordRowHeight;
						CellStyle styleNew = base.GetCellRange(base.Rows.Count - 1, 1).StyleNew;
						styleNew.DataType = this.o0O.0oo0..DataTable.BaseTable.Columns[col2.Name].DataType;
						Column column = this.o0O.0oo0..foxGrid.Cols[col2.Name];
						styleNew.DataMap = column.DataMap;
						styleNew.EditMask = column.EditMask;
						styleNew.Editor = column.Editor;
						styleNew.Format = column.Format;
						styleNew.ImageMap = column.ImageMap;
						if (styleNew.DataType == typeof(string))
						{
							styleNew.WordWrap = true;
						}
						base.Rows[base.Rows.Count - 1].ImageAndText = column.ImageAndText;
					}
				}
			}
			finally
			{
				List<string>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			base.SelectionMode = SelectionModeEnum.Cell;
			base.FocusRect = FocusRectEnum.Solid;
			base.AllowResizing = AllowResizingEnum.BothUniform;
			base.Cols[1].TextAlign = TextAlignEnum.LeftCenter;
			base.AutoClipboard = true;
			this.AutoSizeCol(0, 10);
			base.KeyActionEnter = KeyActionEnum.MoveDown;
			base.KeyActionTab = KeyActionEnum.MoveDown;
			this.CellButtonImage = a.oO0.oOO_O_.().ToBitmap();
			base.DrawMode = DrawModeEnum.OwnerDraw;
			base.Cols[0].Style = base.Styles.Fixed;
			this.oO0oo._O.();
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x000C1BBC File Offset: 0x000BFDBC
		internal void <<EMPTY_NAME>>()
		{
			int num = base.Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				string a_ = base.Rows[i].UserData.ToString();
				base.Rows[i].Visible = this.o0O.0oo0..Cols[a_].ShowInRecordGrid;
				base.Rows[1].Height = base.Rows.DefaultSize * this.o0O.0oo0..Cols[a_].RecordRowHeight;
				base[i, 0] = this.o0O.0oo0..Cols[a_].ShortCaption;
			}
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x000C1C78 File Offset: 0x000BFE78
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null)
			{
				this.o0O.0oo0..Current[base.Rows[A_1.Row].UserData.ToString()] = RuntimeHelpers.GetObjectValue(this.GetData(A_1.Row, A_1.Col));
				this.o0O.0oo0..foxGrid.o_0OoO.OO0Oo0O.(this.o0O.0oo0..foxGrid.Row, this.o0O.0oo0..foxGrid.Cols[base.Rows[A_1.Row].UserData.ToString()].Index, new RecordGrid(this));
			}
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x000C1D30 File Offset: 0x000BFF30
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null && A_1.Col > 0)
			{
				if (this.o0O.0oo0..Current == null || this.o0O.0oo0..Position < 0 || Operators.CompareString(this.o0O.0oo0..Cols[base.Rows[A_1.Row].UserData.ToString()].DataCol.BaseColumn.Expression, "", true) > 0)
				{
					A_1.Cancel = true;
					return;
				}
				CellRange cellRange = base.GetCellRange(A_1.Row, A_1.Col);
				RowColEventArgs rowColEventArgs = new RowColEventArgs(this.o0O.0oo0..foxGrid.Row, this.o0O.0oo0..foxGrid.Cols[base.Rows[A_1.Row].UserData.ToString()].Index);
				this.o0O.0oo0..foxGrid.o_0OoO.OO0Oo0O.(this, rowColEventArgs, new RecordGrid(this));
				A_1.Cancel = rowColEventArgs.Cancel;
				this.o0O.0oo0..foxGrid.OOO_0o0.Ooo0_. = !A_1.Cancel;
				Column column = this.o0O.0oo0..foxGrid.Cols[base.Rows[A_1.Row].UserData.ToString()];
				cellRange.StyleNew.Editor = column.Editor;
				cellRange.StyleNew.ComboList = column.ComboList;
				cellRange.StyleNew.DataMap = column.DataMap;
				cellRange.StyleNew.ImageMap = column.ImageMap;
			}
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x000C1ED5 File Offset: 0x000C00D5
		internal void <<EMPTY_NAME>>()
		{
			this.o0O.0oo0.(null);
			this.o0O.0oo0.(null);
		}

		// Token: 0x06001BBE RID: 7102 RVA: 0x000C1EE5 File Offset: 0x000C00E5
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO0oo._O.();
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x000C1EF0 File Offset: 0x000C00F0
		internal void <<EMPTY_NAME>>()
		{
			DataRowView dataRowView = this.o0O.0oo0..View.oo_Oo_Oo._oo.();
			if (dataRowView == null)
			{
				int num = base.Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					this.SetData(i, 1, null, false);
				}
			}
			else
			{
				int num2 = base.Rows.Count - 1;
				for (int j = 0; j <= num2; j++)
				{
					this.SetData(j, 1, RuntimeHelpers.GetObjectValue(dataRowView[base.Rows[j].UserData.ToString()]), false);
				}
			}
			base.Invalidate();
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x000C1F8C File Offset: 0x000C018C
		private void <<EMPTY_NAME>>(object A_0, DataColumnChangeEventArgs A_1)
		{
			if (this.o0O.0oo0..Current != null && A_1.Row == this.o0O.0oo0..Current.DataRow.BaseRow)
			{
				int num = base.Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					string text = base.Rows[i].UserData.ToString();
					if (Operators.CompareString(text, A_1.Column.ColumnName, true) == 0)
					{
						if (A_1.ProposedValue == DBNull.Value)
						{
							this.SetData(i, 1, null);
						}
						else
						{
							this.SetData(i, 1, RuntimeHelpers.GetObjectValue(A_1.ProposedValue));
						}
					}
					else if (Operators.CompareString(text, "", true) > 0 && Operators.CompareString(this.oo0.0O0O_o_.().Columns[text].Expression, "", true) > 0)
					{
						this.SetData(i, 1, RuntimeHelpers.GetObjectValue(A_1.Row[text]));
					}
				}
			}
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x000C2090 File Offset: 0x000C0290
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null)
			{
				this.o0O.0oo0..Cols[base.Rows[A_1.Row].UserData.ToString()];
				this.o0O.0oo0..foxGrid.O__.0.(this.o0O.0oo0..foxGrid.Row, this.o0O.0oo0..foxGrid.Cols[base.Rows[A_1.Row].UserData.ToString()].Index, new RecordGrid(this));
				A_1.Cancel = true;
			}
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x000C2138 File Offset: 0x000C0338
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Col col = this.o0O.0oo0..Cols[base.Rows[base.Row].UserData.ToString()];
			DataCol dataCol = this.o0O.0oo0..DataTable.DataCols[col.Name];
			DataRow dataRow = this.o0O.0oo0..Current.DataRow;
			if (base[base.Row, base.Col] != null && base[base.Row, base.Col] != DBNull.Value)
			{
				string a_ = base[base.Row, base.Col].ToString();
				OooOOoOOo.o__o0__O_0O.0_.(dataRow, dataCol, dataCol.FTPClient, a_, dataCol.AutoUpdate);
			}
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x000C21FC File Offset: 0x000C03FC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Col col = this.o0O.0oo0..Cols[base.Rows[base.Row].UserData.ToString()];
			DataCol dataCol = this.o0O.0oo0..DataTable.DataCols[col.Name];
			DataRow dataRow = this.o0O.0oo0..Current.DataRow;
			if (base[base.Row, base.Col] != null && base[base.Row, base.Col] != DBNull.Value)
			{
				string text = base[base.Row, base.Col].ToString();
				if (!text.StartsWith("[") || !text.EndsWith("]"))
				{
					OooOOoOOo.o__o0__O_0O.0_.(dataRow, dataCol, dataCol.FTPClient, text, dataCol.AutoUpdate);
				}
			}
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x000C22D8 File Offset: 0x000C04D8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Col col = this.o0O.0oo0..Cols[base.Rows[base.Row].UserData.ToString()];
			DataCol dataCol = this.o0O.0oo0..DataTable.DataCols[col.Name];
			DataRow dataRow = this.o0O.0oo0..Current.DataRow;
			List<string> list = new List<string>();
			list = OooOOoOOo.Oo._oOo0Oo__oo.(dataRow, dataCol, dataCol.FTPClient, "");
			if (list != null && list.Count > 0)
			{
				string text = list[0];
				int maxLength = dataCol.MaxLength;
				if (maxLength < text.Length && maxLength > 0)
				{
					MessageBox.Show("文件路径长度超过当前列允许输入的最大长度；请在菜单中，执行\"更改列\"命令，调整列的长度属性，或将列类型改为备注型。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				this.o0O.0oo0..O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(this.o0O.0oo0., this.o0O.0oo0..View.oo_Oo_Oo._oo.().Row, dataCol.Name));
				base[base.Row, base.Col] = text;
				this.oo0__o0.00O.(this, new RowColEventArgs(base.Row, base.Col));
			}
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x000C23FC File Offset: 0x000C05FC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Col col = this.o0O.0oo0..Cols[base.Rows[base.Row].UserData.ToString()];
			DataCol dataCol = this.o0O.0oo0..DataTable.DataCols[col.Name];
			string text = OooOOoOOo.Oo._oOo0Oo__oo.(this.o0O.0oo0..Current.DataRow, dataCol, dataCol.FTPClient, "");
			if (Operators.CompareString(text, "", true) > 0)
			{
				int maxLength = dataCol.MaxLength;
				if (maxLength < text.Length && maxLength > 0)
				{
					MessageBox.Show("文件路径长度超过当前列允许输入的最大长度；请在菜单中，执行\"更改列\"命令，调整列的长度属性，或将列类型改为备注型。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				this.o0O.0oo0..O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(this.o0O.0oo0., this.o0O.0oo0..View.oo_Oo_Oo._oo.().Row, dataCol.Name));
				base[base.Row, base.Col] = text;
				this.oo0__o0.00O.(this, new RowColEventArgs(base.Row, base.Col));
			}
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x000C2510 File Offset: 0x000C0710
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Col col = this.o0O.0oo0..Cols[base.Rows[base.Row].UserData.ToString()];
			this.o0O.0oo0..O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(this.o0O.0oo0., this.o0O.0oo0..Current.DataRow.BaseRow, col.Name));
			string dataDisplay = this.GetDataDisplay(base.Row, base.Col);
			if (Operators.CompareString(dataDisplay, "", true) > 0)
			{
				DataCol a_ = this.o0O.0oo0..DataTable.DataCols[col.Name];
				if (!OooOOoOOo.oooOoo.Oo.(this.o0O.0oo0..Current.DataRow, a_, dataDisplay))
				{
					return;
				}
			}
			base[base.Row, base.Col] = DBNull.Value;
			this.oo0__o0.00O.(this, new RowColEventArgs(base.Row, base.Col));
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x000C2608 File Offset: 0x000C0808
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null)
			{
				this.o0O.0oo0..foxGrid.O__.0.(RuntimeHelpers.GetObjectValue(A_0), base.Rows[base.Row].UserData.ToString(), new RecordGrid(this));
			}
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000C2654 File Offset: 0x000C0854
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null && base.Col == 1 && base.Row >= 0 && this.o0O.0oo0..Current != null)
			{
				DataRow a_ = this.o0O.0oo0..Current.BaseDataRow;
				string a_2 = base.Rows[base.Row].UserData.ToString();
				if ((A_1.Control && A_1.KeyCode == Keys.X) || (A_1.Shift && A_1.KeyCode == Keys.Delete) || A_1.KeyCode == Keys.Delete)
				{
					this.o0O.0oo0..O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(this.o0O.0oo0., a_, a_2));
					return;
				}
				if ((A_1.Control && A_1.KeyCode == Keys.V) || (A_1.Shift && A_1.KeyCode == Keys.Insert))
				{
					this.o0O.0oo0..O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(this.o0O.0oo0., a_, a_2));
				}
			}
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x000C2750 File Offset: 0x000C0950
		private void <<EMPTY_NAME>>(object A_0, KeyEditEventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null)
			{
				KeyEditEventArgs a_ = new KeyEditEventArgs(this.o0O.0oo0..foxGrid.Row, this.o0O.0oo0..foxGrid.Cols[base.Rows[A_1.Row].UserData.ToString()].Index, new KeyEventArgs(A_1.KeyData));
				this.o0O.0oo0..foxGrid.O__.0.(RuntimeHelpers.GetObjectValue(A_0), a_, base.Rows[A_1.Row].UserData.ToString(), base.Editor, new RecordGrid(this), false);
				A_1.Handled = A_1.Handled;
			}
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x000C280C File Offset: 0x000C0A0C
		private void <<EMPTY_NAME>>(object A_0, KeyPressEditEventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null)
			{
				KeyPressEditEventArgs keyPressEditEventArgs = new KeyPressEditEventArgs(this.o0O.0oo0..foxGrid.Row, this.o0O.0oo0..foxGrid.Cols[base.Rows[A_1.Row].UserData.ToString()].Index, A_1.KeyChar);
				this.o0O.0oo0..foxGrid.O__.0.(RuntimeHelpers.GetObjectValue(A_0), keyPressEditEventArgs, base.Editor, new RecordGrid(this));
				A_1.Handled = keyPressEditEventArgs.Handled;
			}
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x000C28A4 File Offset: 0x000C0AA4
		private void <<EMPTY_NAME>>(object A_0, KeyEditEventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null)
			{
				KeyEditEventArgs a_ = new KeyEditEventArgs(this.o0O.0oo0..foxGrid.Row, this.o0O.0oo0..foxGrid.Cols[base.Rows[A_1.Row].UserData.ToString()].Index, new KeyEventArgs(A_1.KeyData));
				this.o0O.0oo0..foxGrid.OoO_oo.O0.(RuntimeHelpers.GetObjectValue(A_0), a_, base.Rows[A_1.Row].UserData.ToString(), base.Editor, new RecordGrid(this));
				A_1.Handled = A_1.Handled;
			}
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x000C295C File Offset: 0x000C0B5C
		private void <<EMPTY_NAME>>(object A_0, OwnerDrawCellEventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null && A_1.Col == 1)
			{
				string a_ = base.Rows[A_1.Row].UserData.ToString();
				if (this.o0O.0oo0..Cols[a_].DataCol.ExtendColumnType == ExtendColumnTypeEnum.色彩)
				{
					Rectangle bounds = A_1.Bounds;
					if (this.Selection.Contains(A_1.Row, A_1.Col))
					{
						bounds = new Rectangle(bounds.X + 1, bounds.Y + 1, bounds.Width - 4, bounds.Height - 4);
						A_1.Graphics.DrawRectangle(Pens.Gray, bounds);
						bounds = new Rectangle(bounds.X + 2, bounds.Y + 2, bounds.Width - 3, bounds.Height - 3);
					}
					else
					{
						bounds = new Rectangle(bounds.X + 2, bounds.Y + 2, bounds.Width - 5, bounds.Height - 5);
					}
					if (base[A_1.Row, A_1.Col] != null && base[A_1.Row, A_1.Col] != DBNull.Value)
					{
						A_1.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(Conversions.ToInteger(base[A_1.Row, A_1.Col]))), bounds);
					}
					A_1.DrawCell(DrawCellFlags.Border);
					A_1.Handled = true;
				}
				else if (this.o0O.0oo0..Cols[a_].DataCol.ExtendColumnType == ExtendColumnTypeEnum.时段 && base[A_1.Row, A_1.Col] != null && base[A_1.Row, A_1.Col] != DBNull.Value)
				{
					double a_2 = Conversions.ToDouble(base[A_1.Row, A_1.Col]);
					string text = "";
					if (O00O0_oo_.Ooo_Oo.O0ooO.(a_2, ref text))
					{
						A_1.Text = text;
					}
				}
				if (!A_1.Handled)
				{
					MethodInfo methodInfo = this.o0O.0oo0..DataTable.OO_Oo.O____00.;
					if (methodInfo == null && this.o0O.0oo0..DataTable.GlobalHandler.DrawCell && O00O0_oo_.O__o00o0.Ooo..O.OO_oO_O00_00. != null)
					{
						methodInfo = O00O0_oo_.O__o00o0.Ooo..O.OO_oO_O00_00.;
					}
					if (methodInfo != null && this.o0O.0oo0..Current != null)
					{
						Col a_3 = this.o0O.0oo0..Cols[base.Rows[A_1.Row].UserData.ToString()];
						DrawCellEventArgs drawCellEventArgs = new DrawCellEventArgs(this.o0O.0oo0., this.o0O.0oo0..Current, a_3, A_1, this, false);
						try
						{
							methodInfo.Invoke(null, new object[]
							{
								drawCellEventArgs
							});
							if (!A_1.Handled && Operators.CompareString(drawCellEventArgs.Style, "", true) > 0)
							{
								string name = "User" + drawCellEventArgs.Style;
								if (this.o0O.0oo0..Grid.Styles.Contains(name) && !base.Styles.Contains(name))
								{
									base.Styles.Add(name, this.o0O.0oo0..Grid.Styles[name]);
								}
								if (base.Styles.Contains(name))
								{
									A_1.Style = base.Styles[name];
								}
							}
						}
						catch (Exception a_4)
						{
							if (methodInfo == O00O0_oo_.O__o00o0.Ooo..O.OO_oO_O00_00.)
							{
								O00O0_oo_.O__o00o0.Ooo..O.OO_oO_O00_00. = null;
								O0_0_O__.o0OOo__._o.(a_4, "全局表事件,DrawCell");
							}
							else
							{
								this.o0O.0oo0..DataTable.OO_Oo.O____00. = null;
								O0_0_O__.o0OOo__._o.(a_4, "表，" + this.o0O.0oo0..DataTable.Name + "，DrawCell");
							}
							MessageBox.Show("DrawCell事件执行错误，在您修正代码之前，将暂停执行该事件代码！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
				}
			}
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x000C2D58 File Offset: 0x000C0F58
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null)
			{
				RowColEventArgs a_ = new RowColEventArgs(this.o0O.0oo0..foxGrid.Row, this.o0O.0oo0..foxGrid.Cols[base.Rows[A_1.Row].UserData.ToString()].Index);
				this.o0O.0oo0..foxGrid.OOO0.OO.(this, a_, new RecordGrid(this));
			}
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x000C2DD0 File Offset: 0x000C0FD0
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null)
			{
				if (this.o0O.0oo0..foxGrid.O._00_0_. == BooleanEnum.Default)
				{
					RowColEventArgs rowColEventArgs = new RowColEventArgs(this.o0O.0oo0..foxGrid.Row, this.o0O.0oo0..foxGrid.Cols[base.Rows[A_1.Row].UserData.ToString()].Index);
					this.o0O.0oo0..foxGrid.OOO_0o0.Ooo0_.(this, rowColEventArgs, new RecordGrid(this));
					A_1.Cancel = rowColEventArgs.Cancel;
					return;
				}
				if (this.o0O.0oo0..foxGrid.O._00_0_. == BooleanEnum.False)
				{
					A_1.Cancel = true;
				}
				this.o0O.0oo0..foxGrid.O._00_0_. = BooleanEnum.Default;
			}
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x000C2E98 File Offset: 0x000C1098
		private void <<EMPTY_NAME>>(object A_0, ValidateEditEventArgs A_1)
		{
			if (this.o0_.0ooo_.() != null)
			{
				ValidateEditEventArgs validateEditEventArgs = new ValidateEditEventArgs(this.o0O.0oo0..foxGrid.Row, this.o0O.0oo0..foxGrid.Cols[base.Rows[A_1.Row].UserData.ToString()].Index, A_1.Checkbox);
				this.o0O.0oo0..foxGrid.OOO0.OO.(this, validateEditEventArgs, new RecordGrid(this));
				A_1.Cancel = validateEditEventArgs.Cancel;
				if (!A_1.Cancel)
				{
					this.Oo_0___.o_.();
				}
			}
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x000C2F34 File Offset: 0x000C1134
		internal void <<EMPTY_NAME>>()
		{
			System.Windows.Forms.Control editor = base.GetCellRange(base.Row, base.Col).StyleNew.Editor;
			if (base.Editor != null && base.Editor is C1DropDownControl && base.Editor == base.Editor)
			{
				((C1DropDownControl)base.Editor).OpenDropDown();
			}
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x000C2F94 File Offset: 0x000C1194
		internal void <<EMPTY_NAME>>()
		{
			System.Windows.Forms.Control editor = base.GetCellRange(base.Row, base.Col).StyleNew.Editor;
			if (base.Editor != null && base.Editor is C1DropDownControl && base.Editor == base.Editor)
			{
				((C1DropDownControl)base.Editor).CloseDropDown();
			}
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x000C2FF4 File Offset: 0x000C11F4
		public bool <<EMPTY_NAME>>()
		{
			System.Windows.Forms.Control editor = base.GetCellRange(base.Row, base.Col).StyleNew.Editor;
			bool droppedDown;
			if (base.Editor != null && base.Editor is C1DropDownControl && base.Editor == base.Editor)
			{
				droppedDown = ((C1DropDownControl)base.Editor).DroppedDown;
			}
			return droppedDown;
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x000C3056 File Offset: 0x000C1256
		private void <<EMPTY_NAME>>(object A_0, DataRowChangeEventArgs A_1)
		{
			if (A_1.Action == DataRowAction.Rollback)
			{
				this.oO0oo._O.();
			}
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x000C3068 File Offset: 0x000C1268
		private void <<EMPTY_NAME>>(object A_0, PreviewKeyDownEventArgs A_1)
		{
			if (((this.o0O.0oo0..foxGrid.OOO_0o0.Ooo0_. && OO_00oOO.OSVersion() == 10 && base.Row >= base.Rows.Fixed) & base.Col >= base.Cols.Fixed) && base.Editor == null && A_1.KeyCode == Keys.ProcessKey && base.GetCellRange(base.Row, 1).StyleNew.DataType == typeof(string))
			{
				RowColEventArgs rowColEventArgs = new RowColEventArgs(this.o0O.0oo0..foxGrid.Row, this.o0O.0oo0..foxGrid.Cols[base.Rows[base.Row].UserData.ToString()].Index);
				this.o0O.0oo0..foxGrid.OOO_0o0.Ooo0_.(this, rowColEventArgs, new RecordGrid(this));
				if (rowColEventArgs.Cancel)
				{
					this.o0O.0oo0..foxGrid.O._00_0_. = BooleanEnum.False;
				}
				else
				{
					this.o0O.0oo0..foxGrid.O._00_0_. = BooleanEnum.True;
				}
				if (!rowColEventArgs.Cancel)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(this.GetData(base.Row, base.Col));
					string text = "";
					if (objectValue != null)
					{
						text = objectValue.ToString();
					}
					base.StartEditing();
					Application.DoEvents();
					if (Operators.CompareString(base.Editor.Text, text, true) != 0)
					{
						text = base.Editor.Text;
						base.Editor.Text = "";
						SendKeys.Send(text);
					}
				}
			}
		}

		// Token: 0x04000BAD RID: 2989
		internal Table <<EMPTY_NAME>>;

		// Token: 0x04000BAE RID: 2990
		internal List<string> <<EMPTY_NAME>>;

		// Token: 0x04000BAF RID: 2991
		[CompilerGenerated]
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000BB0 RID: 2992
		[CompilerGenerated]
		private OOOoO__0_o0 <<EMPTY_NAME>>;

		// Token: 0x04000BB1 RID: 2993
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000BB2 RID: 2994
		internal bool <<EMPTY_NAME>>;
	}
}

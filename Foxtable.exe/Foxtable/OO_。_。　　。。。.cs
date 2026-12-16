using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Foxtable.Syscmd;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200034D RID: 845
	[DesignerGenerated]
	internal partial class OO_\u3002_\u3002\u3000\u3000\u3002\u3002\u3002 : Form
	{
		// Token: 0x060033E7 RID: 13287 RVA: 0x00162E20 File Offset: 0x00161020
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oo_o.000_. != null)
				{
					this.oo_o.000_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x00162E60 File Offset: 0x00161060
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O00.oo__o.(new C1FlexGrid());
			this.O00.oo__o.(new C1Button());
			this.O0_OO._OOO.(new C1Button());
			((ISupportInitialize)this.O00.oo__o.()).BeginInit();
			base.SuspendLayout();
			this.O00.oo__o.().ColumnInfo = "10,1,0,0,0,0,Columns:";
			this.O00.oo__o.().Location = new Point(12, 12);
			this.O00.oo__o.().Name = "C1FlexGrid1";
			this.O00.oo__o.().Rows.DefaultSize = 19;
			this.O00.oo__o.().Size = new Size(481, 231);
			this.O00.oo__o.().TabIndex = 0;
			this.O0_OO._OOO.().Location = new Point(328, 258);
			this.O0_OO._OOO.().Name = "Button1";
			this.O0_OO._OOO.().Size = new Size(75, 23);
			this.O0_OO._OOO.().TabIndex = 1;
			this.O0_OO._OOO.().Text = "确定";
			this.O0_OO._OOO.().UseVisualStyleBackColor = true;
			this.O00.oo__o.().Location = new Point(418, 258);
			this.O00.oo__o.().Name = "Button2";
			this.O00.oo__o.().Size = new Size(75, 23);
			this.O00.oo__o.().TabIndex = 2;
			this.O00.oo__o.().Text = "取消";
			this.O00.oo__o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(504, 293);
			base.Controls.Add(this.O00.oo__o.());
			base.Controls.Add(this.O0_OO._OOO.());
			base.Controls.Add(this.O00.oo__o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o...0.O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "标志列设定";
			((ISupportInitialize)this.O00.oo__o.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x0016308D File Offset: 0x0016128D
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.oo_o.000_.;
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x00163095 File Offset: 0x00161295
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.oo_o.000_. = A_0;
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x0016309E File Offset: 0x0016129E
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O00.oo__o.;
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x001630A8 File Offset: 0x001612A8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo.ooO__o0__.);
			C1Button o00.oo__o. = this.O00.oo__o.;
			if (o00.oo__o. != null)
			{
				o00.oo__o..Click -= value;
			}
			this.O00.oo__o. = A_0;
			o00.oo__o. = this.O00.oo__o.;
			if (o00.oo__o. != null)
			{
				o00.oo__o..Click += value;
			}
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x001630EB File Offset: 0x001612EB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_O.0o0_o.;
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x001630F4 File Offset: 0x001612F4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.0_oOO0O.);
			C1Button c1Button = this.o_O.0o0_o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_O.0o0_o. = A_0;
			c1Button = this.o_O.0o0_o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x00163138 File Offset: 0x00161338
		public OO_\u3002_\u3002\u3000\u3000\u3002\u3002\u3002()
		{
			base.Load += this.O_o._oO.;
			base.FormClosed += this.O00.oo__o.;
			this.O00.oo__o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.O00.oo__o.().Styles.SelectedColumnHeader.Clear();
			this.O00.oo__o.().Styles.Alternate.Clear();
			this.O00.oo__o.().Styles.Focus.Clear();
			this.O00.oo__o.().Styles.Focus.MergeWith(this.O00.oo__o.().Styles.Normal);
			this.O00.oo__o.().FocusRect = FocusRectEnum.Solid;
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x001631FC File Offset: 0x001613FC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.O00.oo__o.();
			c1FlexGrid.Cols.Count = 3;
			c1FlexGrid.Cols.Fixed = 0;
			c1FlexGrid.Cols[0].DataType = typeof(string);
			c1FlexGrid.Cols[1].DataType = typeof(bool);
			c1FlexGrid.Cols[2].DataType = typeof(bool);
			c1FlexGrid.Cols[0].Name = "数据表";
			c1FlexGrid.Cols[1].Name = "锁定行标志列";
			c1FlexGrid.Cols[2].Name = "插入行标志列";
			c1FlexGrid.Cols[0].Caption = c1FlexGrid.Cols[0].Name;
			c1FlexGrid.Cols[1].Caption = c1FlexGrid.Cols[1].Name;
			c1FlexGrid.Cols[2].Caption = c1FlexGrid.Cols[2].Name;
			c1FlexGrid.Rows.Count = 1;
			c1FlexGrid.Styles.Fixed.TextAlign = TextAlignEnum.CenterCenter;
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					if (dataTable.frd_IsInnerTable || dataTable.frd_IsOuterTable)
					{
						c1FlexGrid.Rows.Count = c1FlexGrid.Rows.Count + 1;
						c1FlexGrid.Rows[c1FlexGrid.Rows.Count - 1][0] = dataTable.Name;
						if (dataTable.oOoOO.oO0O.)
						{
							c1FlexGrid.Rows[c1FlexGrid.Rows.Count - 1][1] = true;
						}
						if (Operators.CompareString(dataTable.o_0._., "", true) > 0 && dataTable.BaseTable.Columns.Contains("_SortKey"))
						{
							c1FlexGrid.Rows[c1FlexGrid.Rows.Count - 1][2] = true;
						}
					}
				}
			}
			finally
			{
				IEnumerator<DataTable> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			c1FlexGrid.Cols[0].Width = 240;
			c1FlexGrid.Cols[1].Width = 110;
			c1FlexGrid.Cols[2].Width = 110;
			c1FlexGrid = null;
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x00163484 File Offset: 0x00161684
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x0016348C File Offset: 0x0016168C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.O00.oo__o.();
			int num = c1FlexGrid.Rows.Count - 1;
			for (int i = 1; i <= num; i++)
			{
				string a_ = c1FlexGrid.Rows[i][0].ToString();
				if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(c1FlexGrid.Rows[i][1])))
				{
					OO_00oOO.DataTables[a_].O.Oo_oOO0O.();
				}
				else
				{
					OO_00oOO.DataTables[a_].o_.00.();
				}
				if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(c1FlexGrid.Rows[i][2])))
				{
					OO_00oOO.DataTables[a_].o._O_OOo_o_Oo.();
				}
				else
				{
					OO_00oOO.DataTables[a_].o.0_O0O.();
				}
			}
			MessageBox.Show("设置完成，需要重新打开项目才能生效！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			Project.Open(OO_00oOO.ProjectFile, new string[0]);
			base.Close();
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x00163584 File Offset: 0x00161784
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040014D7 RID: 5335
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040014D8 RID: 5336
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040014D9 RID: 5337
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014DA RID: 5338
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000384 RID: 900
	[DesignerGenerated]
	internal partial class O\u3000\u3000\u3000\u3000 : Form
	{
		// Token: 0x06003A2C RID: 14892 RVA: 0x001A0CB3 File Offset: 0x0019EEB3
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.o_O0.0_Oo. != null)
			{
				this.o_O0.0_Oo..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06003A2D RID: 14893 RVA: 0x001A0CD4 File Offset: 0x0019EED4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OOo000o_0O.OO_.(new C1ComboBox());
			this.O___._0_0O.(new Label());
			this.o._o_o_0oO_.(new C1TextBox());
			this.OO.0oOOOOooo0.(new Label());
			this.O0o.o.(new C1Button());
			this.Oo_.0_.(new C1Button());
			this.Oo0Oo.Oooo.(new Label());
			this.OOo000o_0O.OO_.(new C1NumericEdit());
			this.oOoO.0_.(new Label());
			this.OOo000o_0O.OO_.(new Label());
			this.O___._0_0O.(new C1TextBox());
			this.O_oOoo0o.OO0.(new Label());
			this.O0.O_ooo0_O0.(new Label());
			((ISupportInitialize)this.O__00.OO0O.()).BeginInit();
			((ISupportInitialize)this.Oo_.0_.()).BeginInit();
			((ISupportInitialize)this.O__00.OO0O.()).BeginInit();
			((ISupportInitialize)this.Oo.0o_0O0_O_O.()).BeginInit();
			((ISupportInitialize)this.O0o.o.()).BeginInit();
			((ISupportInitialize)this.O0o.o.()).BeginInit();
			base.SuspendLayout();
			this.O__00.OO0O.().AllowSpinLoop = false;
			this.O__00.OO0O.().Cursor = Cursors.Arrow;
			this.O__00.OO0O.().DropDownStyle = DropDownStyle.DropDownList;
			this.O__00.OO0O.().GapHeight = 0;
			this.O__00.OO0O.().ImagePadding = new Padding(0, 0, 0, 0);
			this.O__00.OO0O.().ItemsDisplayMember = "";
			this.O__00.OO0O.().ItemsValueMember = "";
			this.O__00.OO0O.().Location = new Point(84, 148);
			this.O__00.OO0O.().Margin = new Padding(4, 4, 4, 4);
			this.O__00.OO0O.().Name = "cmbDataType";
			this.O__00.OO0O.().Size = new Size(194, 26);
			this.O__00.OO0O.().TabIndex = 2;
			this.O__00.OO0O.().Tag = null;
			this.O0_O_0__0Ooo.O.().AutoSize = true;
			this.O0_O_0__0Ooo.O.().Location = new Point(18, 154);
			this.O0_O_0__0Ooo.O.().Margin = new Padding(4, 0, 4, 0);
			this.O0_O_0__0Ooo.O.().Name = "Label2";
			this.O0_O_0__0Ooo.O.().Size = new Size(53, 18);
			this.O0_O_0__0Ooo.O.().TabIndex = 11;
			this.O0_O_0__0Ooo.O.().Text = "类型:";
			this.Oo_.0_.().Location = new Point(84, 18);
			this.Oo_.0_.().Margin = new Padding(4, 4, 4, 4);
			this.Oo_.0_.().Name = "txtName";
			this.Oo_.0_.().Size = new Size(465, 26);
			this.Oo_.0_.().TabIndex = 0;
			this.Oo_.0_.().Tag = null;
			this.O__00.OO0O.().AutoSize = true;
			this.O__00.OO0O.().Location = new Point(18, 24);
			this.O__00.OO0O.().Margin = new Padding(4, 0, 4, 0);
			this.O__00.OO0O.().Name = "Label1";
			this.O__00.OO0O.().Size = new Size(53, 18);
			this.O__00.OO0O.().TabIndex = 9;
			this.O__00.OO0O.().Text = "名称:";
			this.O__00.OO0O.().Location = new Point(165, 368);
			this.O__00.OO0O.().Margin = new Padding(4, 4, 4, 4);
			this.O__00.OO0O.().Name = "btnOK";
			this.O__00.OO0O.().Size = new Size(112, 34);
			this.O__00.OO0O.().TabIndex = 4;
			this.O__00.OO0O.().Text = "确定";
			this.O__00.OO0O.().UseVisualStyleBackColor = true;
			this.Oo.0o_0O0_O_O.().CausesValidation = false;
			this.Oo.0o_0O0_O_O.().DialogResult = DialogResult.Cancel;
			this.Oo.0o_0O0_O_O.().Location = new Point(286, 368);
			this.Oo.0o_0O0_O_O.().Margin = new Padding(4, 4, 4, 4);
			this.Oo.0o_0O0_O_O.().Name = "btnCancel";
			this.Oo.0o_0O0_O_O.().Size = new Size(112, 34);
			this.Oo.0o_0O0_O_O.().TabIndex = 5;
			this.Oo.0o_0O0_O_O.().Text = "取消";
			this.Oo.0o_0O0_O_O.().UseVisualStyleBackColor = true;
			this.o0.00.().AutoSize = true;
			this.o0.00.().Location = new Point(18, 200);
			this.o0.00.().Margin = new Padding(4, 0, 4, 0);
			this.o0.00.().Name = "lblLenght";
			this.o0.00.().Size = new Size(53, 18);
			this.o0.00.().TabIndex = 15;
			this.o0.00.().Text = "长度:";
			this.O0o.o.().DataType = typeof(byte);
			this.O0o.o.().ImagePadding = new Padding(0, 0, 0, 0);
			this.O0o.o.().Location = new Point(84, 194);
			this.O0o.o.().Margin = new Padding(4, 4, 4, 4);
			this.O0o.o.().Name = "Length";
			this.O0o.o.().PostValidation.Intervals.AddRange(new ValueInterval[]
			{
				new ValueInterval(1L, 255L, true, true)
			});
			this.O0o.o.().Size = new Size(105, 26);
			this.O0o.o.().TabIndex = 3;
			this.O0o.o.().Tag = null;
			this.O0o.o.().Value = 16;
			this.O0o.o.().VisibleButtons = DropDownControlButtonFlags.UpDown;
			this.o._00_0OooO_.().Location = new Point(18, 246);
			this.o._00_0OooO_.().Margin = new Padding(4, 0, 4, 0);
			this.o._00_0OooO_.().Name = "Description";
			this.o._00_0OooO_.().Size = new Size(531, 104);
			this.o._00_0OooO_.().TabIndex = 17;
			this.o._00_0OooO_.().Text = "说明:";
			this.O.Oo0o.().AutoSize = true;
			this.O.Oo0o.().Location = new Point(18, 70);
			this.O.Oo0o.().Margin = new Padding(4, 0, 4, 0);
			this.O.Oo0o.().Name = "Label3";
			this.O.Oo0o.().Size = new Size(53, 18);
			this.O.Oo0o.().TabIndex = 18;
			this.O.Oo0o.().Text = "标题:";
			this.O0o.o.().Location = new Point(84, 64);
			this.O0o.o.().Margin = new Padding(4, 4, 4, 4);
			this.O0o.o.().Name = "txtCaption";
			this.O0o.o.().Size = new Size(465, 26);
			this.O0o.o.().TabIndex = 1;
			this.O0o.o.().Tag = null;
			this.Oo_.0_.().AutoSize = true;
			this.Oo_.0_.().Location = new Point(198, 200);
			this.Oo_.0_.().Margin = new Padding(4, 0, 4, 0);
			this.Oo_.0_.().Name = "Label5";
			this.Oo_.0_.().Size = new Size(242, 18);
			this.Oo_.0_.().TabIndex = 21;
			this.Oo_.0_.().Text = "(字符列允许输入的最大长度)";
			this.o__0_0OoO.0.().Location = new Point(80, 100);
			this.o__0_0OoO.0.().Margin = new Padding(4, 0, 4, 0);
			this.o__0_0OoO.0.().Name = "Label6";
			this.o__0_0OoO.0.().Size = new Size(470, 44);
			this.o__0_0OoO.0.().TabIndex = 22;
			this.o__0_0OoO.0.().Text = "标题是列名更具描述性的表示，可以不输入，直接用列名作为标题。";
			base.AutoScaleDimensions = new SizeF(9f, 18f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.Oo.0o_0O0_O_O.();
			base.ClientSize = new Size(568, 418);
			base.Controls.Add(this.o__0_0OoO.0.());
			base.Controls.Add(this.Oo_.0_.());
			base.Controls.Add(this.O0o.o.());
			base.Controls.Add(this.O.Oo0o.());
			base.Controls.Add(this.o._00_0OooO_.());
			base.Controls.Add(this.O0o.o.());
			base.Controls.Add(this.o0.00.());
			base.Controls.Add(this.Oo.0o_0O0_O_O.());
			base.Controls.Add(this.O__00.OO0O.());
			base.Controls.Add(this.O__00.OO0O.());
			base.Controls.Add(this.O0_O_0__0Ooo.O.());
			base.Controls.Add(this.Oo_.0_.());
			base.Controls.Add(this.O__00.OO0O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(4, 4, 4, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O1.1I.oI";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "增加列";
			((ISupportInitialize)this.O__00.OO0O.()).EndInit();
			((ISupportInitialize)this.Oo_.0_.()).EndInit();
			((ISupportInitialize)this.O__00.OO0O.()).EndInit();
			((ISupportInitialize)this.Oo.0o_0O0_O_O.()).EndInit();
			((ISupportInitialize)this.O0o.o.()).EndInit();
			((ISupportInitialize)this.O0o.o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x001A162D File Offset: 0x0019F82D
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o._o_o_0oO_.;
		}

		// Token: 0x06003A2F RID: 14895 RVA: 0x001A1638 File Offset: 0x0019F838
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O__00.OO0O.);
			C1ComboBox c1ComboBox = this.o._o_o_0oO_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o._o_o_0oO_. = A_0;
			c1ComboBox = this.o._o_o_0oO_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06003A30 RID: 14896 RVA: 0x001A167B File Offset: 0x0019F87B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o._o_o_0oO_.;
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x001A1683 File Offset: 0x0019F883
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o._o_o_0oO_. = A_0;
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x001A168C File Offset: 0x0019F88C
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_O0.0_Oo.;
		}

		// Token: 0x06003A33 RID: 14899 RVA: 0x001A1694 File Offset: 0x0019F894
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_O0.0_Oo. = A_0;
		}

		// Token: 0x06003A34 RID: 14900 RVA: 0x001A169D File Offset: 0x0019F89D
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO_0____.0.;
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x001A16A5 File Offset: 0x0019F8A5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO_0____.0. = A_0;
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x001A16AE File Offset: 0x0019F8AE
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o._o_o_0oO_.;
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x001A16B8 File Offset: 0x0019F8B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo0O0_0O_0_.oO.);
			C1Button c1Button = this.o._o_o_0oO_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o._o_o_0oO_. = A_0;
			c1Button = this.o._o_o_0oO_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003A38 RID: 14904 RVA: 0x001A16FB File Offset: 0x0019F8FB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_0____.0.;
		}

		// Token: 0x06003A39 RID: 14905 RVA: 0x001A1703 File Offset: 0x0019F903
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OO_0____.0. = A_0;
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x001A170C File Offset: 0x0019F90C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo._o0o_o.;
		}

		// Token: 0x06003A3B RID: 14907 RVA: 0x001A1714 File Offset: 0x0019F914
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo._o0o_o. = A_0;
		}

		// Token: 0x06003A3C RID: 14908 RVA: 0x001A171D File Offset: 0x0019F91D
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.o_O0.0_Oo.;
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x001A1725 File Offset: 0x0019F925
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.o_O0.0_Oo. = A_0;
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x001A172E File Offset: 0x0019F92E
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO_0o.0O0.;
		}

		// Token: 0x06003A3F RID: 14911 RVA: 0x001A1736 File Offset: 0x0019F936
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO_0o.0O0. = A_0;
		}

		// Token: 0x06003A40 RID: 14912 RVA: 0x001A173F File Offset: 0x0019F93F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.0O_O.;
		}

		// Token: 0x06003A41 RID: 14913 RVA: 0x001A1747 File Offset: 0x0019F947
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.0O_O. = A_0;
		}

		// Token: 0x06003A42 RID: 14914 RVA: 0x001A1750 File Offset: 0x0019F950
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oO.0_0o_oO_o.;
		}

		// Token: 0x06003A43 RID: 14915 RVA: 0x001A1758 File Offset: 0x0019F958
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oO.0_0o_oO_o. = A_0;
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x001A1761 File Offset: 0x0019F961
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO0O_o._.;
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x001A1769 File Offset: 0x0019F969
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO0O_o._. = A_0;
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x001A1772 File Offset: 0x0019F972
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooOo_O.o.;
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x001A177A File Offset: 0x0019F97A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooOo_O.o. = A_0;
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x001A1784 File Offset: 0x0019F984
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O__00.OO0O.().ItemsDisplayMember = "DisplayName";
			this.O__00.OO0O.().ItemsValueMember = "DataType";
			this.O__00.OO0O.().TranslateValue = true;
			if (OO_00oOO.DataTables[this.o_O0.0_Oo.].frd_IsTemporary || O__OO0__O.oO_OO0.OOoOO.(OO_00oOO.DataTables[this.o_O0.0_Oo.].frd_Connection))
			{
				this.O__00.OO0O.().ItemsDataSource = DataTypePair.CreateDataTypePairs(false);
			}
			else
			{
				this.O__00.OO0O.().ItemsDataSource = DataTypePair.CreateDataTypePairs(true);
			}
			this.O__00.OO0O.().SelectedIndex = 0;
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x001A1820 File Offset: 0x0019FA20
		public O\u3000\u3000\u3000\u3000(string A_0, bool A_1)
		{
			base.Load += this.o00_00o.O0O.;
			base.FormClosed += this.O__00.OO0O.;
			this.O0o.o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oO.0_0o_oO_o. = A_0;
			this.o_O0.0_Oo. = OO_00oOO.Tables[A_0].DataTable.Name;
			this.o_O0.0_Oo. = A_1;
			if (this.o_O0.0_Oo.)
			{
				this.Text = "插入列";
			}
			this.Text = this.Text + " - " + this.o_O0.0_Oo.;
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.foxGrid.FindForm() != null && Operators.CompareString(table.DataTable.Name, this.o_O0.0_Oo., true) == 0)
					{
						table._frdTableLayout.O0oO_.o___0_o.();
					}
				}
			}
			finally
			{
				IEnumerator<Table> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
		}

		// Token: 0x06003A4A RID: 14922 RVA: 0x001A1934 File Offset: 0x0019FB34
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				OO_00oOO.SystemReady = false;
				if (this.O__00.OO0O.().SelectedItem != null && O__OO0__O.O.__.(this.Oo_.0_.().Text.Trim(), "列名称", 64, false))
				{
					string text = this.Oo_.0_.().Text.Trim();
					ColumnDataTypeEnum columnDataTypeEnum = (ColumnDataTypeEnum)Conversions.ToInteger(this.O__00.OO0O.().SelectedItem);
					int num = Conversions.ToInteger(this.O0o.o.().Value);
					try
					{
						IEnumerator enumerator = OO_00oOO.DataTables[this.o_O0.0_Oo.].BaseTable.Columns.GetEnumerator();
						while (enumerator.MoveNext())
						{
							if (Operators.CompareString(((DataColumn)enumerator.Current).ColumnName, text, true) == 0)
							{
								MessageBox.Show("已经存在同名列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					if (OooOOoOOo.oO.Oo_OO.(this.o_O0.0_Oo., text))
					{
						if (OO_00oOO.DataTables[this.o_O0.0_Oo.].frd_IsTemporary)
						{
							DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()];
							DataRow dataRow = dataTable.NewRow();
							dataRow["Table"] = this.o_O0.0_Oo.;
							dataRow["Column"] = text;
							dataRow["DataType"] = columnDataTypeEnum;
							dataRow["Maxlength"] = num;
							dataRow["Expression"] = "";
							dataTable.Rows.Add(dataRow);
							if (Operators.CompareString(this.O0o.o.().Text.Trim(), "", true) != 0)
							{
								DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
								{
									this.o_O0.0_Oo.,
									text
								});
								if (dataRow2 == null)
								{
									dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].NewRow();
									dataRow2["Table"] = this.o_O0.0_Oo.;
									dataRow2["Column"] = text;
									O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Add(dataRow2);
								}
								dataRow2["Config"] = "Caption\v" + this.O0o.o.().Text.Trim();
								OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
							}
							OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()], true);
						}
						else
						{
							OleDbConnection oleDbConnection = OO_00oOO.DataTables[this.o_O0.0_Oo.].frd_Connection;
							OOoOO__0_O_0O oooOO__0_O_0O = new OOoOO__0_O_0O(oleDbConnection, O__OO0__O.oO_OO0.OOoOO.(oleDbConnection), oleDbConnection == O00O0_oo_.O_._0o_Oo0.());
							string o_oO._.;
							if (oleDbConnection == O00O0_oo_.O_._0o_Oo0.())
							{
								o_oO._. = this.o_O0.0_Oo.;
							}
							else
							{
								o_oO._. = OO_00oOO.DataTables[this.o_O0.0_Oo.].o_oO._.;
							}
							O00Oo0o__ o00Oo0o__ = oooOO__0_O_0O.O0._OO_0.().o.o00o_.(o_oO._.);
							if (o00Oo0o__.O0.00oOO0o.().oO_O0O.oO00_0.(text))
							{
								MessageBox.Show("已经存在同名列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							o00Oo0o__.O0.00oOO0o.().oO_O0O.oO00_0.(text, columnDataTypeEnum, int.MinValue);
							if (Operators.CompareString(this.O0o.o.().Text.Trim(), "", true) != 0)
							{
								o00Oo0o__.O0.00oOO0o.().O.oo0_0o__.(text).O.oO0o0O__oO.(this.O0o.o.().Text.Trim());
							}
							if (columnDataTypeEnum == ColumnDataTypeEnum.String)
							{
								o00Oo0o__.O0.00oOO0o.().O.oo0_0o__.(text).oO_O0O.oO00_0.(num);
							}
							oooOO__0_O_0O.O_.oO0_0oOOOOO.(true, false);
							OO_00oOO.DataTables[this.o_O0.0_Oo.].oO0._o.();
						}
						if (columnDataTypeEnum == ColumnDataTypeEnum.String)
						{
							OO_00oOO.DataTables[this.o_O0.0_Oo.].DataCols.Add(text, OooOOoOOo.oooOoo.Oo.(columnDataTypeEnum), num, "");
						}
						else
						{
							OO_00oOO.DataTables[this.o_O0.0_Oo.].DataCols.Add(text, OooOOoOOo.oooOoo.Oo.(columnDataTypeEnum), -1, "");
						}
						if (!OO_00oOO.DataTables[this.o_O0.0_Oo.].frd_IsTemporary)
						{
							OO_00oOO.DataTables[this.o_O0.0_Oo.].DataCols[text].IsTemporary = false;
						}
						try
						{
							foreach (Table table in OO_00oOO.Tables)
							{
								if (table.foxGrid.FindForm() != null)
								{
									table.o.____O_.(true, true);
									if (Operators.CompareString(table.DataTable.Name, this.o_O0.0_Oo., true) == 0)
									{
										table._frdTableLayout.ooO._O.();
									}
								}
							}
						}
						finally
						{
							IEnumerator<Table> enumerator2;
							if (enumerator2 != null)
							{
								enumerator2.Dispose();
							}
						}
						oO0__0Oo0 oO0__0Oo = OO_00oOO.CurrentTable.foxGrid;
						if (this.o_O0.0_Oo. && oO0__0Oo.Col > oO0__0Oo.Cols.Fixed - 1 && oO0__0Oo.Cols.Contains(text))
						{
							oO0__0Oo.Cols[text].Move(oO0__0Oo.Col);
						}
						if (oO0__0Oo.Cols.Contains(text))
						{
							oO0__0Oo.Col = oO0__0Oo.Cols.IndexOf(text);
							oO0__0Oo.ShowCell(oO0__0Oo.Row, oO0__0Oo.Col);
						}
						try
						{
							foreach (Table table2 in OO_00oOO.Tables)
							{
								if (Operators.CompareString(table2.DataTable.Name, this.o_O0.0_Oo., true) == 0)
								{
									if (table2.Cols.Contains(text))
									{
										table2.Cols[text].o0._.();
										table2.Cols[text].OpenWindow(0);
									}
									table2.NeedSaveSetting = true;
									table2.O_000.o0_0_0O_.();
								}
							}
						}
						finally
						{
							IEnumerator<Table> enumerator3;
							if (enumerator3 != null)
							{
								enumerator3.Dispose();
							}
						}
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
						base.DialogResult = DialogResult.OK;
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				OO_00oOO.SystemReady = true;
			}
		}

		// Token: 0x06003A4B RID: 14923 RVA: 0x001A1FD4 File Offset: 0x001A01D4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0o.o.().Enabled = (Conversions.ToInteger(this.O__00.OO0O.().SelectedItem) == 202);
			this.o._00_0OooO_.().Text = "说明:" + O0_0_O__.oO.0oO_0O.((ColumnDataTypeEnum)Conversions.ToInteger(this.O__00.OO0O.().SelectedItem));
		}

		// Token: 0x06003A4C RID: 14924 RVA: 0x001A202D File Offset: 0x001A022D
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040017D6 RID: 6102
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040017D7 RID: 6103
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040017D8 RID: 6104
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017D9 RID: 6105
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040017DA RID: 6106
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017DB RID: 6107
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017DC RID: 6108
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017DD RID: 6109
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017DE RID: 6110
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x040017DF RID: 6111
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017E0 RID: 6112
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017E1 RID: 6113
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040017E2 RID: 6114
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017E3 RID: 6115
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017E4 RID: 6116
		private string <<EMPTY_NAME>>;

		// Token: 0x040017E5 RID: 6117
		private string <<EMPTY_NAME>>;

		// Token: 0x040017E6 RID: 6118
		private bool <<EMPTY_NAME>>;
	}
}

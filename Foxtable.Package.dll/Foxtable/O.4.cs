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
	// Token: 0x02000374 RID: 884
	[DesignerGenerated]
	internal partial class O\u3000\u3000\u3000\u3000 : Form
	{
		// Token: 0x060037BE RID: 14270 RVA: 0x0017B58B File Offset: 0x0017978B
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.o_O0.0_Oo. != null)
			{
				this.o_O0.0_Oo..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x060037BF RID: 14271 RVA: 0x0017B5AC File Offset: 0x001797AC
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

		// Token: 0x060037C0 RID: 14272 RVA: 0x0017BF05 File Offset: 0x0017A105
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o._o_o_0oO_.;
		}

		// Token: 0x060037C1 RID: 14273 RVA: 0x0017BF10 File Offset: 0x0017A110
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

		// Token: 0x060037C2 RID: 14274 RVA: 0x0017BF53 File Offset: 0x0017A153
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o._o_o_0oO_.;
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x0017BF5B File Offset: 0x0017A15B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o._o_o_0oO_. = A_0;
		}

		// Token: 0x060037C4 RID: 14276 RVA: 0x0017BF64 File Offset: 0x0017A164
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_O0.0_Oo.;
		}

		// Token: 0x060037C5 RID: 14277 RVA: 0x0017BF6C File Offset: 0x0017A16C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_O0.0_Oo. = A_0;
		}

		// Token: 0x060037C6 RID: 14278 RVA: 0x0017BF75 File Offset: 0x0017A175
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO_0____.0.;
		}

		// Token: 0x060037C7 RID: 14279 RVA: 0x0017BF7D File Offset: 0x0017A17D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO_0____.0. = A_0;
		}

		// Token: 0x060037C8 RID: 14280 RVA: 0x0017BF86 File Offset: 0x0017A186
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o._o_o_0oO_.;
		}

		// Token: 0x060037C9 RID: 14281 RVA: 0x0017BF90 File Offset: 0x0017A190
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

		// Token: 0x060037CA RID: 14282 RVA: 0x0017BFD3 File Offset: 0x0017A1D3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_0____.0.;
		}

		// Token: 0x060037CB RID: 14283 RVA: 0x0017BFDB File Offset: 0x0017A1DB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OO_0____.0. = A_0;
		}

		// Token: 0x060037CC RID: 14284 RVA: 0x0017BFE4 File Offset: 0x0017A1E4
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo._o0o_o.;
		}

		// Token: 0x060037CD RID: 14285 RVA: 0x0017BFEC File Offset: 0x0017A1EC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo._o0o_o. = A_0;
		}

		// Token: 0x060037CE RID: 14286 RVA: 0x0017BFF5 File Offset: 0x0017A1F5
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.o_O0.0_Oo.;
		}

		// Token: 0x060037CF RID: 14287 RVA: 0x0017BFFD File Offset: 0x0017A1FD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.o_O0.0_Oo. = A_0;
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x0017C006 File Offset: 0x0017A206
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO_0o.0O0.;
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x0017C00E File Offset: 0x0017A20E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO_0o.0O0. = A_0;
		}

		// Token: 0x060037D2 RID: 14290 RVA: 0x0017C017 File Offset: 0x0017A217
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.0O_O.;
		}

		// Token: 0x060037D3 RID: 14291 RVA: 0x0017C01F File Offset: 0x0017A21F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.0O_O. = A_0;
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x0017C028 File Offset: 0x0017A228
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oO.0_0o_oO_o.;
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x0017C030 File Offset: 0x0017A230
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oO.0_0o_oO_o. = A_0;
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x0017C039 File Offset: 0x0017A239
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO0O_o._.;
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x0017C041 File Offset: 0x0017A241
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO0O_o._. = A_0;
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x0017C04A File Offset: 0x0017A24A
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooOo_O.o.;
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x0017C052 File Offset: 0x0017A252
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooOo_O.o. = A_0;
		}

		// Token: 0x060037DA RID: 14298 RVA: 0x0017C05C File Offset: 0x0017A25C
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

		// Token: 0x060037DB RID: 14299 RVA: 0x0017C0F8 File Offset: 0x0017A2F8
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

		// Token: 0x060037DC RID: 14300 RVA: 0x0017C20C File Offset: 0x0017A40C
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

		// Token: 0x060037DD RID: 14301 RVA: 0x0017C8AC File Offset: 0x0017AAAC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0o.o.().Enabled = (Conversions.ToInteger(this.O__00.OO0O.().SelectedItem) == 202);
			this.o._00_0OooO_.().Text = "说明:" + O0_0_O__.oO.0oO_0O.((ColumnDataTypeEnum)Conversions.ToInteger(this.O__00.OO0O.().SelectedItem));
		}

		// Token: 0x060037DE RID: 14302 RVA: 0x0017C905 File Offset: 0x0017AB05
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040016FD RID: 5885
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040016FE RID: 5886
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040016FF RID: 5887
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001700 RID: 5888
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001701 RID: 5889
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001702 RID: 5890
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001703 RID: 5891
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001704 RID: 5892
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001705 RID: 5893
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001706 RID: 5894
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001707 RID: 5895
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001708 RID: 5896
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001709 RID: 5897
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400170A RID: 5898
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400170B RID: 5899
		private string <<EMPTY_NAME>>;

		// Token: 0x0400170C RID: 5900
		private string <<EMPTY_NAME>>;

		// Token: 0x0400170D RID: 5901
		private bool <<EMPTY_NAME>>;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Microsoft.Office.Interop.Word;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000462 RID: 1122
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class o\u3002\u3000\u3002 : Form
	{
		// Token: 0x06004AD8 RID: 19160 RVA: 0x001F81AC File Offset: 0x001F63AC
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0.__o. != null)
				{
					this.o0.__o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06004AD9 RID: 19161 RVA: 0x001F81EC File Offset: 0x001F63EC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OOoO_.O0.(new C1ComboBox());
			this.OOO000.oO0O.(new Label());
			this.Oo0__._oOo.(new Label());
			this.ooo0_00._o_OO.(new C1NumericEdit());
			this.oOo0_.0_oO00.(new C1Button());
			this.OO_.oO0o_.(new C1Button());
			this.ooo0_00._o_OO.(new CheckedListBox());
			this.OOoO_.O0.(new Label());
			this.ooo0_00._o_OO.(new ListBox());
			this.oO00o.oOO_0.(new Label());
			this.OOoO_.O0.(new C1Button());
			this.OOO000.oO0O.(new C1Button());
			this.Oo0__._oOo.(new C1Button());
			((ISupportInitialize)this.oO_._OOO.()).BeginInit();
			((ISupportInitialize)this.oO_._OOO.()).BeginInit();
			((ISupportInitialize)this.OOO_.000.()).BeginInit();
			((ISupportInitialize)this.oOO.0_.()).BeginInit();
			((ISupportInitialize)this.OooO0oO_00.o.()).BeginInit();
			((ISupportInitialize)this.o_o0Ooo.OO0.()).BeginInit();
			((ISupportInitialize)this.o_O.Oo0_o0O0.()).BeginInit();
			base.SuspendLayout();
			this.oO_._OOO.().AllowSpinLoop = false;
			this.oO_._OOO.().Cursor = Cursors.Arrow;
			this.oO_._OOO.().DropDownStyle = DropDownStyle.DropDownList;
			this.oO_._OOO.().GapHeight = 0;
			this.oO_._OOO.().ImagePadding = new Padding(0);
			this.oO_._OOO.().ItemsDisplayMember = "";
			this.oO_._OOO.().ItemsValueMember = "";
			this.oO_._OOO.().Location = new System.Drawing.Point(13, 30);
			this.oO_._OOO.().Name = "cmbTables";
			this.oO_._OOO.().Size = new Size(210, 19);
			this.oO_._OOO.().TabIndex = 0;
			this.oO_._OOO.().Tag = null;
			this.O.oOoO_o0OoO.().AutoSize = true;
			this.O.oOoO_o0OoO.().Location = new System.Drawing.Point(13, 11);
			this.O.oOoO_o0OoO.().Name = "Label1";
			this.O.oOoO_o0OoO.().Size = new Size(71, 12);
			this.O.oOoO_o0OoO.().TabIndex = 1;
			this.O.oOoO_o0OoO.().Text = "选择关联表:";
			this.Oo.O_0__oo0o.().AutoSize = true;
			this.Oo.O_0__oo0o.().Location = new System.Drawing.Point(242, 11);
			this.Oo.O_0__oo0o.().Name = "Label3";
			this.Oo.O_0__oo0o.().Size = new Size(59, 12);
			this.Oo.O_0__oo0o.().TabIndex = 4;
			this.Oo.O_0__oo0o.().Text = "打印行数:";
			this.oO_._OOO.().ImagePadding = new Padding(0);
			this.oO_._OOO.().Location = new System.Drawing.Point(244, 30);
			this.oO_._OOO.().Name = "NumericUpDown1";
			ValueIntervalCollection intervals = this.oO_._OOO.().PostValidation.Intervals;
			ValueInterval[] array = new ValueInterval[1];
			int num = 0;
			int[] array2 = new int[4];
			array2[0] = 1;
			object minValue = new decimal(array2);
			int[] array3 = new int[4];
			array3[0] = 100;
			array[num] = new ValueInterval(minValue, new decimal(array3), true, true);
			intervals.AddRange(array);
			this.oO_._OOO.().Size = new Size(117, 19);
			this.oO_._OOO.().TabIndex = 5;
			this.oO_._OOO.().Tag = null;
			C1TextBox c1TextBox = this.oO_._OOO.();
			int[] array4 = new int[4];
			array4[0] = 5;
			c1TextBox.Value = new decimal(array4);
			this.oO_._OOO.().VisibleButtons = DropDownControlButtonFlags.UpDown;
			this.OOO_.000.().Location = new System.Drawing.Point(281, 367);
			this.OOO_.000.().Name = "btnOk";
			this.OOO_.000.().Size = new Size(75, 23);
			this.OOO_.000.().TabIndex = 6;
			this.OOO_.000.().Text = "确定";
			this.OOO_.000.().UseVisualStyleBackColor = true;
			this.oOO.0_.().Location = new System.Drawing.Point(362, 367);
			this.oOO.0_.().Name = "btnCancel";
			this.oOO.0_.().Size = new Size(75, 23);
			this.oOO.0_.().TabIndex = 7;
			this.oOO.0_.().Text = "取消";
			this.oOO.0_.().UseVisualStyleBackColor = true;
			this.oO_._OOO.().CheckOnClick = true;
			this.oO_._OOO.().FormattingEnabled = true;
			this.oO_._OOO.().Location = new System.Drawing.Point(11, 87);
			this.oO_._OOO.().Name = "lstCols";
			this.oO_._OOO.().Size = new Size(212, 260);
			this.oO_._OOO.().TabIndex = 2;
			this.OooO0oO_00.o.().AutoSize = true;
			this.OooO0oO_00.o.().Location = new System.Drawing.Point(11, 68);
			this.OooO0oO_00.o.().Name = "Label2";
			this.OooO0oO_00.o.().Size = new Size(47, 12);
			this.OooO0oO_00.o.().TabIndex = 3;
			this.OooO0oO_00.o.().Text = "选择列:";
			this.oO_._OOO.().FormattingEnabled = true;
			this.oO_._OOO.().IntegralHeight = false;
			this.oO_._OOO.().ItemHeight = 12;
			this.oO_._OOO.().Location = new System.Drawing.Point(229, 87);
			this.oO_._OOO.().Name = "lstFields";
			this.oO_._OOO.().Size = new Size(208, 260);
			this.oO_._OOO.().TabIndex = 9;
			this.oO_._OOO.().AutoSize = true;
			this.oO_._OOO.().Location = new System.Drawing.Point(229, 68);
			this.oO_._OOO.().Name = "Label4";
			this.oO_._OOO.().Size = new Size(47, 12);
			this.oO_._OOO.().TabIndex = 10;
			this.oO_._OOO.().Text = "已选列:";
			this.OooO0oO_00.o.().Image = a.OOOo00.0_O___.();
			this.OooO0oO_00.o.().Location = new System.Drawing.Point(443, 87);
			this.OooO0oO_00.o.().Name = "btnUp";
			this.OooO0oO_00.o.().Size = new Size(30, 23);
			this.OooO0oO_00.o.().TabIndex = 11;
			this.OooO0oO_00.o.().UseVisualStyleBackColor = true;
			this.o_o0Ooo.OO0.().Image = a.o_0.oO.();
			this.o_o0Ooo.OO0.().Location = new System.Drawing.Point(444, 117);
			this.o_o0Ooo.OO0.().Name = "btnDown";
			this.o_o0Ooo.OO0.().Size = new Size(30, 23);
			this.o_o0Ooo.OO0.().TabIndex = 12;
			this.o_o0Ooo.OO0.().UseVisualStyleBackColor = true;
			this.o_O.Oo0_o0O0.().Location = new System.Drawing.Point(379, 29);
			this.o_O.Oo0_o0O0.().Name = "btnSelectall";
			this.o_O.Oo0_o0O0.().Size = new Size(95, 23);
			this.o_O.Oo0_o0O0.().TabIndex = 13;
			this.o_O.Oo0_o0O0.().Text = "选择所有列";
			this.o_O.Oo0_o0O0.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(485, 404);
			base.Controls.Add(this.o_O.Oo0_o0O0.());
			base.Controls.Add(this.o_o0Ooo.OO0.());
			base.Controls.Add(this.OooO0oO_00.o.());
			base.Controls.Add(this.oO_._OOO.());
			base.Controls.Add(this.oO_._OOO.());
			base.Controls.Add(this.oOO.0_.());
			base.Controls.Add(this.OOO_.000.());
			base.Controls.Add(this.oO_._OOO.());
			base.Controls.Add(this.Oo.O_0__oo0o.());
			base.Controls.Add(this.OooO0oO_00.o.());
			base.Controls.Add(this.oO_._OOO.());
			base.Controls.Add(this.O.oOoO_o0OoO.());
			base.Controls.Add(this.oO_._OOO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.1.OO._.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "插入关联表";
			((ISupportInitialize)this.oO_._OOO.()).EndInit();
			((ISupportInitialize)this.oO_._OOO.()).EndInit();
			((ISupportInitialize)this.OOO_.000.()).EndInit();
			((ISupportInitialize)this.oOO.0_.()).EndInit();
			((ISupportInitialize)this.OooO0oO_00.o.()).EndInit();
			((ISupportInitialize)this.o_o0Ooo.OO0.()).EndInit();
			((ISupportInitialize)this.o_O.Oo0_o0O0.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06004ADA RID: 19162 RVA: 0x001F8A6C File Offset: 0x001F6C6C
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.ooo0_00._o_OO.;
		}

		// Token: 0x06004ADB RID: 19163 RVA: 0x001F8A74 File Offset: 0x001F6C74
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.OOO_.000.);
			C1ComboBox c1ComboBox = this.ooo0_00._o_OO.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.ooo0_00._o_OO. = A_0;
			c1ComboBox = this.ooo0_00._o_OO.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06004ADC RID: 19164 RVA: 0x001F8AB7 File Offset: 0x001F6CB7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0.__o.;
		}

		// Token: 0x06004ADD RID: 19165 RVA: 0x001F8ABF File Offset: 0x001F6CBF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0.__o. = A_0;
		}

		// Token: 0x06004ADE RID: 19166 RVA: 0x001F8AC8 File Offset: 0x001F6CC8
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO.O_o.;
		}

		// Token: 0x06004ADF RID: 19167 RVA: 0x001F8AD0 File Offset: 0x001F6CD0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO.O_o. = A_0;
		}

		// Token: 0x06004AE0 RID: 19168 RVA: 0x001F8AD9 File Offset: 0x001F6CD9
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.o0.__o.;
		}

		// Token: 0x06004AE1 RID: 19169 RVA: 0x001F8AE1 File Offset: 0x001F6CE1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.o0.__o. = A_0;
		}

		// Token: 0x06004AE2 RID: 19170 RVA: 0x001F8AEA File Offset: 0x001F6CEA
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooo0_00._o_OO.;
		}

		// Token: 0x06004AE3 RID: 19171 RVA: 0x001F8AF4 File Offset: 0x001F6CF4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOO.0_.);
			C1Button c1Button = this.ooo0_00._o_OO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.ooo0_00._o_OO. = A_0;
			c1Button = this.ooo0_00._o_OO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004AE4 RID: 19172 RVA: 0x001F8B37 File Offset: 0x001F6D37
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_o.0O0.;
		}

		// Token: 0x06004AE5 RID: 19173 RVA: 0x001F8B40 File Offset: 0x001F6D40
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOOO0O_oo.0oO.);
			C1Button c1Button = this.o_o.0O0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_o.0O0. = A_0;
			c1Button = this.o_o.0O0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004AE6 RID: 19174 RVA: 0x001F8B83 File Offset: 0x001F6D83
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.o0.__o.;
		}

		// Token: 0x06004AE7 RID: 19175 RVA: 0x001F8B8C File Offset: 0x001F6D8C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			ItemCheckEventHandler value = new ItemCheckEventHandler(this.OOoO_.O0.);
			CheckedListBox checkedListBox = this.o0.__o.;
			if (checkedListBox != null)
			{
				checkedListBox.ItemCheck -= value;
			}
			this.o0.__o. = A_0;
			checkedListBox = this.o0.__o.;
			if (checkedListBox != null)
			{
				checkedListBox.ItemCheck += value;
			}
		}

		// Token: 0x06004AE8 RID: 19176 RVA: 0x001F8BCF File Offset: 0x001F6DCF
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O___0.__O0.;
		}

		// Token: 0x06004AE9 RID: 19177 RVA: 0x001F8BD7 File Offset: 0x001F6DD7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O___0.__O0. = A_0;
		}

		// Token: 0x06004AEA RID: 19178 RVA: 0x001F8BE0 File Offset: 0x001F6DE0
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o0.__o.;
		}

		// Token: 0x06004AEB RID: 19179 RVA: 0x001F8BE8 File Offset: 0x001F6DE8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.o0.__o. = A_0;
		}

		// Token: 0x06004AEC RID: 19180 RVA: 0x001F8BF1 File Offset: 0x001F6DF1
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_Oo0o._.;
		}

		// Token: 0x06004AED RID: 19181 RVA: 0x001F8BF9 File Offset: 0x001F6DF9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_Oo0o._. = A_0;
		}

		// Token: 0x06004AEE RID: 19182 RVA: 0x001F8C02 File Offset: 0x001F6E02
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO00o.oOO_0.;
		}

		// Token: 0x06004AEF RID: 19183 RVA: 0x001F8C0C File Offset: 0x001F6E0C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_oOO__o.0oO0.);
			C1Button c1Button = this.oO00o.oOO_0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO00o.oOO_0. = A_0;
			c1Button = this.oO00o.oOO_0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004AF0 RID: 19184 RVA: 0x001F8C4F File Offset: 0x001F6E4F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOOo.OO0O0OO.;
		}

		// Token: 0x06004AF1 RID: 19185 RVA: 0x001F8C58 File Offset: 0x001F6E58
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_0_ooO.o0O_O_.);
			C1Button c1Button = this.oOOo.OO0O0OO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oOOo.OO0O0OO. = A_0;
			c1Button = this.oOOo.OO0O0OO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004AF2 RID: 19186 RVA: 0x001F8C9B File Offset: 0x001F6E9B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO0.__.;
		}

		// Token: 0x06004AF3 RID: 19187 RVA: 0x001F8CA4 File Offset: 0x001F6EA4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo.O0_O.);
			C1Button oo0.__. = this.OO0.__.;
			if (oo0.__. != null)
			{
				oo0.__..Click -= value;
			}
			this.OO0.__. = A_0;
			oo0.__. = this.OO0.__.;
			if (oo0.__. != null)
			{
				oo0.__..Click += value;
			}
		}

		// Token: 0x06004AF4 RID: 19188 RVA: 0x001F8CE7 File Offset: 0x001F6EE7
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x06004AF5 RID: 19189 RVA: 0x001F8CF0 File Offset: 0x001F6EF0
		public o\u3002\u3000\u3002(Microsoft.Office.Interop.Word.Application A_0, Table A_1)
		{
			base.Load += this.o0OO.O.;
			base.FormClosed += this.o_O.Oo0_o0O0.;
			this.oO_._OOO.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o0.__o. = A_1;
			this.o0.__o. = A_0;
		}

		// Token: 0x06004AF6 RID: 19190 RVA: 0x001F8D50 File Offset: 0x001F6F50
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				foreach (object obj in O00O0_oo_.o0._OO.().Relations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (Operators.CompareString(dataRelation.ParentTable.TableName, this.o0.__o..Name, true) == 0 && !this.oO_._OOO.().Items.Contains(dataRelation.ChildTable.TableName))
					{
						this.oO_._OOO.().Items.Add(dataRelation.ChildTable.TableName);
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
			if (this.oO_._OOO.().Items.Count > 0)
			{
				this.oO_._OOO.().SelectedIndex = 0;
				return;
			}
			MessageBox.Show("不存在可插入的关联子表!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06004AF7 RID: 19191 RVA: 0x001F8E34 File Offset: 0x001F7034
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO_._OOO.().Items.Clear();
			try
			{
				foreach (DataCol dataCol in OO_00oOO.DataTables[this.oO_._OOO.().SelectedItem.ToString()].DataCols)
				{
					this.oO_._OOO.().Items.Add(dataCol.Name);
				}
			}
			finally
			{
				IEnumerator<DataCol> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			this.oO_._OOO.().SelectedIndex = 0;
		}

		// Token: 0x06004AF8 RID: 19192 RVA: 0x001F8EC8 File Offset: 0x001F70C8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.oO_._OOO.().Text, "", true) > 0 && this.oO_._OOO.().Items.Count > 0)
			{
				this.o0.__o..Selection.TypeParagraph();
				Tables tables = this.o0.__o..Selection.Document.Tables;
				Range range = this.o0.__o..Selection.Range;
				int numRows = Math.Max(2, Conversions.ToInteger(this.oO_._OOO.().Value) + 1);
				int count = this.oO_._OOO.().Items.Count;
				object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
				object objectValue2 = RuntimeHelpers.GetObjectValue(Missing.Value);
				Table table = tables.Add(range, numRows, count, ref objectValue, ref objectValue2);
				table.Borders.Enable = 1;
				table.Borders.OutsideLineWidth = WdLineWidth.wdLineWidth050pt;
				table.Rows[1].Alignment = WdRowAlignment.wdAlignRowCenter;
				string text = this.oO_._OOO.().Text;
				int num = this.oO_._OOO.().Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					string text2 = this.oO_._OOO.().Items[i].ToString();
					table.Cell(1, i + 1).Range.Text = text2;
					table.Cell(1, i + 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
					int count2 = table.Rows.Count;
					for (int j = 2; j <= count2; j++)
					{
						table.Cell(j, i + 1).Range.Text = string.Concat(new string[]
						{
							"[@",
							text,
							",",
							text2,
							",",
							Conversions.ToString(j - 1),
							"]"
						});
						if (OO_00oOO.Tables[text].Cols[text2].IsNumeric())
						{
							table.Cell(j, i + 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphRight;
						}
						else
						{
							table.Cell(j, i + 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphLeft;
						}
					}
				}
				base.Close();
				return;
			}
			MessageBox.Show("请选择要打印的关联表和列!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06004AF9 RID: 19193 RVA: 0x001F911C File Offset: 0x001F731C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			bool value = this.oO_._OOO.().CheckedItems.Count != this.oO_._OOO.().Items.Count;
			int num = this.oO_._OOO.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				this.oO_._OOO.().SetItemChecked(i, value);
			}
		}

		// Token: 0x06004AFA RID: 19194 RVA: 0x001F9180 File Offset: 0x001F7380
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			string text = this.oO_._OOO.().Items[A_1.Index].ToString();
			if (A_1.NewValue == CheckState.Checked)
			{
				if (!this.oO_._OOO.().Items.Contains(text))
				{
					this.oO_._OOO.().Items.Add(text);
					return;
				}
			}
			else if (this.oO_._OOO.().Items.Contains(text))
			{
				this.oO_._OOO.().Items.Remove(text);
			}
		}

		// Token: 0x06004AFB RID: 19195 RVA: 0x001F91FC File Offset: 0x001F73FC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oO_._OOO.().SelectedIndex > 0)
			{
				string item = this.oO_._OOO.().SelectedItem.ToString();
				int num = this.oO_._OOO.().SelectedIndex - 1;
				this.oO_._OOO.().Items.RemoveAt(this.oO_._OOO.().SelectedIndex);
				this.oO_._OOO.().Items.Insert(num, item);
				this.oO_._OOO.().SelectedIndex = num;
			}
		}

		// Token: 0x06004AFC RID: 19196 RVA: 0x001F9270 File Offset: 0x001F7470
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oO_._OOO.().SelectedIndex < this.oO_._OOO.().Items.Count - 1)
			{
				string item = this.oO_._OOO.().SelectedItem.ToString();
				int num = this.oO_._OOO.().SelectedIndex + 1;
				this.oO_._OOO.().Items.RemoveAt(this.oO_._OOO.().SelectedIndex);
				this.oO_._OOO.().Items.Insert(num, item);
				this.oO_._OOO.().SelectedIndex = num;
			}
		}

		// Token: 0x06004AFD RID: 19197 RVA: 0x001F92F4 File Offset: 0x001F74F4
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001EBA RID: 7866
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001EBB RID: 7867
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001EBC RID: 7868
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001EBD RID: 7869
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001EBE RID: 7870
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001EBF RID: 7871
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EC0 RID: 7872
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EC1 RID: 7873
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001EC2 RID: 7874
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001EC3 RID: 7875
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04001EC4 RID: 7876
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001EC5 RID: 7877
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EC6 RID: 7878
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EC7 RID: 7879
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EC8 RID: 7880
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001EC9 RID: 7881
		private Microsoft.Office.Interop.Word.Application <<EMPTY_NAME>>;
	}
}

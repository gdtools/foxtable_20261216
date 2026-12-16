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
	// Token: 0x02000474 RID: 1140
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class o\u3002\u3000\u3002 : Form
	{
		// Token: 0x06004D91 RID: 19857 RVA: 0x0022F174 File Offset: 0x0022D374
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

		// Token: 0x06004D92 RID: 19858 RVA: 0x0022F1B4 File Offset: 0x0022D3B4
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

		// Token: 0x06004D93 RID: 19859 RVA: 0x0022FA34 File Offset: 0x0022DC34
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.ooo0_00._o_OO.;
		}

		// Token: 0x06004D94 RID: 19860 RVA: 0x0022FA3C File Offset: 0x0022DC3C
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

		// Token: 0x06004D95 RID: 19861 RVA: 0x0022FA7F File Offset: 0x0022DC7F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0.__o.;
		}

		// Token: 0x06004D96 RID: 19862 RVA: 0x0022FA87 File Offset: 0x0022DC87
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0.__o. = A_0;
		}

		// Token: 0x06004D97 RID: 19863 RVA: 0x0022FA90 File Offset: 0x0022DC90
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO.O_o.;
		}

		// Token: 0x06004D98 RID: 19864 RVA: 0x0022FA98 File Offset: 0x0022DC98
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO.O_o. = A_0;
		}

		// Token: 0x06004D99 RID: 19865 RVA: 0x0022FAA1 File Offset: 0x0022DCA1
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.o0.__o.;
		}

		// Token: 0x06004D9A RID: 19866 RVA: 0x0022FAA9 File Offset: 0x0022DCA9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.o0.__o. = A_0;
		}

		// Token: 0x06004D9B RID: 19867 RVA: 0x0022FAB2 File Offset: 0x0022DCB2
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooo0_00._o_OO.;
		}

		// Token: 0x06004D9C RID: 19868 RVA: 0x0022FABC File Offset: 0x0022DCBC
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

		// Token: 0x06004D9D RID: 19869 RVA: 0x0022FAFF File Offset: 0x0022DCFF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_o.0O0.;
		}

		// Token: 0x06004D9E RID: 19870 RVA: 0x0022FB08 File Offset: 0x0022DD08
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

		// Token: 0x06004D9F RID: 19871 RVA: 0x0022FB4B File Offset: 0x0022DD4B
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.o0.__o.;
		}

		// Token: 0x06004DA0 RID: 19872 RVA: 0x0022FB54 File Offset: 0x0022DD54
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

		// Token: 0x06004DA1 RID: 19873 RVA: 0x0022FB97 File Offset: 0x0022DD97
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O___0.__O0.;
		}

		// Token: 0x06004DA2 RID: 19874 RVA: 0x0022FB9F File Offset: 0x0022DD9F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O___0.__O0. = A_0;
		}

		// Token: 0x06004DA3 RID: 19875 RVA: 0x0022FBA8 File Offset: 0x0022DDA8
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o0.__o.;
		}

		// Token: 0x06004DA4 RID: 19876 RVA: 0x0022FBB0 File Offset: 0x0022DDB0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.o0.__o. = A_0;
		}

		// Token: 0x06004DA5 RID: 19877 RVA: 0x0022FBB9 File Offset: 0x0022DDB9
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_Oo0o._.;
		}

		// Token: 0x06004DA6 RID: 19878 RVA: 0x0022FBC1 File Offset: 0x0022DDC1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_Oo0o._. = A_0;
		}

		// Token: 0x06004DA7 RID: 19879 RVA: 0x0022FBCA File Offset: 0x0022DDCA
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO00o.oOO_0.;
		}

		// Token: 0x06004DA8 RID: 19880 RVA: 0x0022FBD4 File Offset: 0x0022DDD4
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

		// Token: 0x06004DA9 RID: 19881 RVA: 0x0022FC17 File Offset: 0x0022DE17
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOOo.OO0O0OO.;
		}

		// Token: 0x06004DAA RID: 19882 RVA: 0x0022FC20 File Offset: 0x0022DE20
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

		// Token: 0x06004DAB RID: 19883 RVA: 0x0022FC63 File Offset: 0x0022DE63
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO0.__.;
		}

		// Token: 0x06004DAC RID: 19884 RVA: 0x0022FC6C File Offset: 0x0022DE6C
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

		// Token: 0x06004DAD RID: 19885 RVA: 0x0022FCAF File Offset: 0x0022DEAF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x06004DAE RID: 19886 RVA: 0x0022FCB8 File Offset: 0x0022DEB8
		public o\u3002\u3000\u3002(Microsoft.Office.Interop.Word.Application A_0, Table A_1)
		{
			base.Load += this.o0OO.O.;
			base.FormClosed += this.o_O.Oo0_o0O0.;
			this.oO_._OOO.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o0.__o. = A_1;
			this.o0.__o. = A_0;
		}

		// Token: 0x06004DAF RID: 19887 RVA: 0x0022FD18 File Offset: 0x0022DF18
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

		// Token: 0x06004DB0 RID: 19888 RVA: 0x0022FDFC File Offset: 0x0022DFFC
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

		// Token: 0x06004DB1 RID: 19889 RVA: 0x0022FE90 File Offset: 0x0022E090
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

		// Token: 0x06004DB2 RID: 19890 RVA: 0x002300E4 File Offset: 0x0022E2E4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			bool value = this.oO_._OOO.().CheckedItems.Count != this.oO_._OOO.().Items.Count;
			int num = this.oO_._OOO.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				this.oO_._OOO.().SetItemChecked(i, value);
			}
		}

		// Token: 0x06004DB3 RID: 19891 RVA: 0x00230148 File Offset: 0x0022E348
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

		// Token: 0x06004DB4 RID: 19892 RVA: 0x002301C4 File Offset: 0x0022E3C4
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

		// Token: 0x06004DB5 RID: 19893 RVA: 0x00230238 File Offset: 0x0022E438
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

		// Token: 0x06004DB6 RID: 19894 RVA: 0x002302BC File Offset: 0x0022E4BC
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001FAA RID: 8106
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001FAB RID: 8107
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001FAC RID: 8108
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001FAD RID: 8109
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001FAE RID: 8110
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001FAF RID: 8111
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FB0 RID: 8112
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FB1 RID: 8113
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001FB2 RID: 8114
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001FB3 RID: 8115
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04001FB4 RID: 8116
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001FB5 RID: 8117
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FB6 RID: 8118
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FB7 RID: 8119
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001FB8 RID: 8120
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001FB9 RID: 8121
		private Microsoft.Office.Interop.Word.Application <<EMPTY_NAME>>;
	}
}

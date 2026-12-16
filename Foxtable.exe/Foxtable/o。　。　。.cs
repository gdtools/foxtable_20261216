using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using ActiproSoftware.UI.WinForms.Controls.SyntaxEditor.EditActions;
using C1.Win.C1Command;
using C1.Win.C1Input;
using Foxtable.Syscmd;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000060 RID: 96
	[DesignerGenerated]
	internal partial class o\u3002\u3000\u3002\u3000\u3002\u3000 : Form
	{
		// Token: 0x06000313 RID: 787 RVA: 0x00009A27 File Offset: 0x00007C27
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.ooO_OO0o.0o_. != null)
			{
				this.ooO_OO0o.0o_..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00009A48 File Offset: 0x00007C48
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.ooO.0_Oo.(new C1Button());
			this.O_oo_.0.(new C1Button());
			this.o0_.O0o__0_o_0.(new C1Button());
			this.oo00o00.oo.(new C1Button());
			this.ooO.0_Oo.(new o0o_O00oo_0o_());
			this.Oo_o00.o_.(new C1Button());
			this.Oo0_OOo00.o0o.(new C1Button());
			this.O.0_o_.(new C1Button());
			this.O.O0O.(new C1Button());
			((ISupportInitialize)this.ooo_O.o0_oO0o_.()).BeginInit();
			((ISupportInitialize)this.Oo_o00.o_.()).BeginInit();
			((ISupportInitialize)this.oo.O0_.()).BeginInit();
			((ISupportInitialize)this.oO_o_OO_.O_.()).BeginInit();
			((ISupportInitialize)this.o.__O_.()).BeginInit();
			((ISupportInitialize)this.OO0_.0O_oo.()).BeginInit();
			((ISupportInitialize)this.o_o__OO.O.()).BeginInit();
			((ISupportInitialize)this.O_O00o0.oOo.()).BeginInit();
			base.SuspendLayout();
			this.ooo_O.o0_oO0o_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.ooo_O.o0_oO0o_.().Location = new Point(897, 563);
			this.ooo_O.o0_oO0o_.().Name = "Button1";
			this.ooo_O.o0_oO0o_.().Size = new Size(75, 24);
			this.ooo_O.o0_oO0o_.().TabIndex = 5;
			this.ooo_O.o0_oO0o_.().Text = "确定";
			this.ooo_O.o0_oO0o_.().UseVisualStyleBackColor = true;
			this.Oo_o00.o_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.Oo_o00.o_.().Location = new Point(816, 563);
			this.Oo_o00.o_.().Name = "Button3";
			this.Oo_o00.o_.().Size = new Size(75, 24);
			this.Oo_o00.o_.().TabIndex = 4;
			this.Oo_o00.o_.().Text = "帮助";
			this.Oo_o00.o_.().UseVisualStyleBackColor = true;
			this.oo.O0_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oo.O0_.().Location = new Point(12, 563);
			this.oo.O0_.().Name = "Button5";
			this.oo.O0_.().Size = new Size(85, 24);
			this.oo.O0_.().TabIndex = 1;
			this.oo.O0_.().Text = "查找替换";
			this.oo.O0_.().UseVisualStyleBackColor = true;
			this.oO_o_OO_.O_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oO_o_OO_.O_.().Location = new Point(104, 563);
			this.oO_o_OO_.O_.().Name = "btnCommand";
			this.oO_o_OO_.O_.().Size = new Size(85, 24);
			this.oO_o_OO_.O_.().TabIndex = 2;
			this.oO_o_OO_.O_.().Text = "命令窗口";
			this.oO_o_OO_.O_.().UseVisualStyleBackColor = true;
			this.OO0_.0O_oo.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.OO0_.0O_oo.().ooOo_oO0Oo.O.(null);
			this.OO0_.0O_oo.().Location = new Point(12, 12);
			this.OO0_.0O_oo.().Margin = new Padding(4);
			this.OO0_.0O_oo.().Name = "MyCodeEditor1";
			this.OO0_.0O_oo.().Size = new Size(960, 533);
			this.OO0_.0O_oo.().oo_.o_oooO0_.("");
			this.OO0_.0O_oo.().TabIndex = 0;
			this.o.__O_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.o.__O_.().Location = new Point(196, 563);
			this.o.__O_.().Name = "btnSQL";
			this.o.__O_.().Size = new Size(85, 24);
			this.o.__O_.().TabIndex = 7;
			this.o.__O_.().Text = "执行SQL";
			this.o.__O_.().UseVisualStyleBackColor = true;
			this.OO0_.0O_oo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.OO0_.0O_oo.().Location = new Point(380, 563);
			this.OO0_.0O_oo.().Name = "C1Button2";
			this.OO0_.0O_oo.().Size = new Size(85, 24);
			this.OO0_.0O_oo.().TabIndex = 12;
			this.OO0_.0O_oo.().Text = "隐藏帮助";
			this.OO0_.0O_oo.().UseVisualStyleBackColor = true;
			this.o_o__OO.O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.o_o__OO.O.().Location = new Point(288, 563);
			this.o_o__OO.O.().Name = "btnOrientation";
			this.o_o__OO.O.().Size = new Size(85, 24);
			this.o_o__OO.O.().TabIndex = 11;
			this.o_o__OO.O.().Text = "纵向";
			this.o_o__OO.O.().UseVisualStyleBackColor = true;
			this.O_O00o0.oOo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.O_O00o0.oOo.().Location = new Point(735, 562);
			this.O_O00o0.oOo.().Name = "C1Button1";
			this.O_O00o0.oOo.().Size = new Size(75, 24);
			this.O_O00o0.oOo.().TabIndex = 13;
			this.O_O00o0.oOo.().Text = "重排";
			this.O_O00o0.oOo.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(984, 598);
			base.Controls.Add(this.O_O00o0.oOo.());
			base.Controls.Add(this.OO0_.0O_oo.());
			base.Controls.Add(this.o_o__OO.O.());
			base.Controls.Add(this.o.__O_.());
			base.Controls.Add(this.oO_o_OO_.O_.());
			base.Controls.Add(this.oo.O0_.());
			base.Controls.Add(this.Oo_o00.o_.());
			base.Controls.Add(this.OO0_.0O_oo.());
			base.Controls.Add(this.ooo_O.o0_oO0o_.());
			base.KeyPreview = true;
			base.Name = "o..o...O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "代码编辑器";
			((ISupportInitialize)this.ooo_O.o0_oO0o_.()).EndInit();
			((ISupportInitialize)this.Oo_o00.o_.()).EndInit();
			((ISupportInitialize)this.oo.O0_.()).EndInit();
			((ISupportInitialize)this.oO_o_OO_.O_.()).EndInit();
			((ISupportInitialize)this.o.__O_.()).EndInit();
			((ISupportInitialize)this.OO0_.0O_oo.()).EndInit();
			((ISupportInitialize)this.o_o__OO.O.()).EndInit();
			((ISupportInitialize)this.O_O00o0.oOo.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000A085 File Offset: 0x00008285
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooO_OO0o.0o_.;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000A090 File Offset: 0x00008290
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_._00_0oO.);
			C1Button c1Button = this.ooO_OO0o.0o_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.ooO_OO0o.0o_. = A_0;
			c1Button = this.ooO_OO0o.0o_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000A0D3 File Offset: 0x000082D3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_.O__0_OO_OO.;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000A0DC File Offset: 0x000082DC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__0oo.0o.);
			C1Button c1Button = this.oO_.O__0_OO_OO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_.O__0_OO_OO. = A_0;
			c1Button = this.oO_.O__0_OO_OO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000A11F File Offset: 0x0000831F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo_.o_O__O_O.;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000A128 File Offset: 0x00008328
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.0OO_0oo_.);
			C1Button c1Button = this.oo_.o_O__O_O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo_.o_O__O_O. = A_0;
			c1Button = this.oo_.o_O__O_O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000A16B File Offset: 0x0000836B
		[CompilerGenerated]
		internal virtual o0o_O00oo_0o_ <<EMPTY_NAME>>()
		{
			return this.ooO_OO0o.0o_.;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000A173 File Offset: 0x00008373
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(o0o_O00oo_0o_ A_0)
		{
			this.ooO_OO0o.0o_. = A_0;
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000A17C File Offset: 0x0000837C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.O_0oO0__0O_.;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000A184 File Offset: 0x00008384
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_o_.Ooo.);
			C1Button oo.O_0oO0__0O_. = this.OO.O_0oO0__0O_.;
			if (oo.O_0oO0__0O_. != null)
			{
				oo.O_0oO0__0O_..Click -= value;
			}
			this.OO.O_0oO0__0O_. = A_0;
			oo.O_0oO0__0O_. = this.OO.O_0oO0__0O_.;
			if (oo.O_0oO0__0O_. != null)
			{
				oo.O_0oO0__0O_..Click += value;
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000A1C7 File Offset: 0x000083C7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.0oOo0ooo.;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000A1D0 File Offset: 0x000083D0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0__.0.);
			C1Button o.0oOo0ooo. = this.O.0oOo0ooo.;
			if (o.0oOo0ooo. != null)
			{
				o.0oOo0ooo..Click -= value;
			}
			this.O.0oOo0ooo. = A_0;
			o.0oOo0ooo. = this.O.0oOo0ooo.;
			if (o.0oOo0ooo. != null)
			{
				o.0oOo0ooo..Click += value;
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000A213 File Offset: 0x00008413
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_00.__.;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000A21C File Offset: 0x0000841C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_o.0O.);
			C1Button o_00.__. = this.O_00.__.;
			if (o_00.__. != null)
			{
				o_00.__..Click -= value;
			}
			this.O_00.__. = A_0;
			o_00.__. = this.O_00.__.;
			if (o_00.__. != null)
			{
				o_00.__..Click += value;
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000A25F File Offset: 0x0000845F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0_.O0o__0_o_0.;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000A268 File Offset: 0x00008468
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooooOo0O0._.);
			C1Button c1Button = this.o0_.O0o__0_o_0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0_.O0o__0_o_0. = A_0;
			c1Button = this.o0_.O0o__0_o_0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000A2AB File Offset: 0x000084AB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.O_o.;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000A2B4 File Offset: 0x000084B4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0.Oo.);
			C1Button c1Button = this.o.O_o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.O_o. = A_0;
			c1Button = this.o.O_o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000A2F8 File Offset: 0x000084F8
		public o\u3002\u3000\u3002\u3000\u3002\u3000(string A_0, string A_1, string A_2 = null)
		{
			base.FormClosing += this.O._OO_oo0_oOoO.;
			base.KeyDown += this.O._OO_oo0_oOoO.;
			base.Closed += this.Oo._00.;
			base.Load += this.ooo_O.o0_oO0o_.;
			this.oo.00o0oo. = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			this.OO0_.0O_oo.();
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.OO0_.0O_oo.().O0__._OOO0oo.()
			});
			try
			{
				foreach (object obj in this.OO0_.0O_oo.().O0__._OOO0oo.().TabPages)
				{
					C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)obj;
					Main.O0.oOO00..O_00_ooO_o_.O.(c1DockingTabPage.Controls, "(default)");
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
			try
			{
				foreach (object obj2 in base.Controls)
				{
					Control control = (Control)obj2;
					if (control != this.OO0_.0O_oo.())
					{
						Main.O0.oOO00..o_._OO.(new object[]
						{
							control
						});
					}
				}
			}
			finally
			{
				IEnumerator enumerator2;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			this.Ooo.0Oo0. = A_1;
			this.ooO_OO0o.0o_. = A_0;
			this.OO0_.0O_oo.().o.oO0oo_o. = A_0;
			this.OO0_.0O_oo.().O0_oO0OO00.O. = A_1;
			if (Operators.CompareString(A_0, "Global", true) == 0)
			{
				this.Text = "全局代码 - " + A_1;
			}
			else
			{
				this.Text = this.Text + " - " + A_1;
				this.Text = this.Text + " - " + Interaction.IIf(Operators.CompareString(this.ooO_OO0o.0o_., "table", true) == 0, "表事件", this.ooO_OO0o.0o_.).ToString();
			}
			this.oo.00o0oo. = this.OO0_.0O_oo.().o.oo000o_.();
			if (Operators.CompareString(A_0, "Global", true) == 0)
			{
				this.oo.00o0oo..Oo._OOo0. = false;
			}
			this.oo.00o0oo..OO0oO00oO.o0. = A_2;
			this.oo.00o0oo..OOo.0_.();
			this.OO0_.0O_oo.().O00_O____._.();
			if (Operators.CompareString(A_0, "UserFunction", true) == 0)
			{
				this.oo.00o0oo..OO_.oo.("Public Function Test(ByVal Args() As Object) As Object");
				this.oo.00o0oo..OOOoO.O0O0O0.("End Function");
			}
			else if (Operators.CompareString(A_0, "Global", true) == 0)
			{
				string a_ = Ooo_.O._00o.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], this.Ooo.0Oo0.);
				this.oo.00o0oo..OO_.oo.(a_);
				this.oo.00o0oo..OOOoO.O0O0O0.("");
			}
			else if (Operators.CompareString(this.oo.00o0oo..OO0oO00oO.o0., "", true) > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				string str = Ooo_.O._00o.(this.ooO_OO0o.0o_., this.Ooo.0Oo0., true);
				stringBuilder.AppendLine("<System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)>");
				stringBuilder.AppendLine("Public Class tempCalss");
				stringBuilder.AppendLine("Inherits " + str);
				stringBuilder.AppendLine("''' <summary>");
				stringBuilder.AppendLine("''' 返回触发事件的控件");
				stringBuilder.AppendLine("''' </summary>");
				stringBuilder.AppendLine("Public Shadows Property Sender As " + this.oo.00o0oo..OO0oO00oO.o0.);
				stringBuilder.AppendLine("End Class");
				stringBuilder.AppendLine("Public Async Sub Test(ByVal e As tempCalss)");
				this.oo.00o0oo..OO_.oo.(stringBuilder.ToString());
				this.oo.00o0oo..OOOoO.O0O0O0.("End Sub");
			}
			else
			{
				this.oo.00o0oo..OO_.oo.("Public Async Sub Test(" + Ooo_.O._00o.(this.ooO_OO0o.0o_., this.Ooo.0Oo0., false) + ")");
				this.oo.00o0oo..OOOoO.O0O0O0.("End Sub");
			}
			this.oo.00o0oo..oO0oo._.();
			if (Operators.CompareString(A_1, "", true) > 0)
			{
				this.OO0_.0O_oo.().O._o_o_OoOOO.().Items.Add(A_1);
			}
			if (Operators.CompareString(A_0, "UserFunction", true) == 0 && Operators.CompareString(A_1, "test", true) == 0)
			{
				this.OO0_.0O_oo.().o_O0OO.O_0oOo.().Enabled = false;
				this.OO0_.0O_oo.().oOO000.0oOo.().Enabled = false;
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000A758 File Offset: 0x00008958
		internal string <<EMPTY_NAME>>()
		{
			return this.OO0_.0O_oo.().O.__0oo0.();
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000A765 File Offset: 0x00008965
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.OO0_.0O_oo.().oo_.o_oooO0_.(A_0);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000A775 File Offset: 0x00008975
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.ooO.0_Oo.())
			{
				this.OO0_.0O_oo.().oOO0._0_o0_Oo.(false);
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000A794 File Offset: 0x00008994
		private bool <<EMPTY_NAME>>()
		{
			int num;
			bool result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (Operators.CompareString(this.ooO_OO0o.0o_., "Global", true) != 0)
				{
					goto IL_1E2;
				}
				IL_1F:
				num2 = 3;
				string text = "";
				IL_28:
				num2 = 4;
				foreach (DataRow dataRow in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Select("[Type] = " + Conversions.ToString(19)))
				{
					IL_65:
					num2 = 5;
					string a_ = O00O0_oo_.O.oO__o.();
					IL_6E:
					num2 = 6;
					string text2 = "";
					IL_77:
					num2 = 7;
					if (Operators.CompareString(dataRow["Name"].ToString(), this.Ooo.0Oo0., true) == 0)
					{
						IL_98:
						num2 = 8;
						text2 = this.OO0_.0O_oo.();
					}
					else
					{
						IL_A7:
						num2 = 10;
						text2 = dataRow["Config"].ToString();
						IL_BD:
						num2 = 11;
						if (text2.StartsWith("[") && text2.EndsWith("]"))
						{
							IL_DC:
							num2 = 12;
							text2 = text2.TrimStart(new char[]
							{
								'['
							}).TrimEnd(new char[]
							{
								']'
							});
							IL_103:
							num2 = 13;
							a_ = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., O00O0_oo_.O.oO__o.().Substring(0, 5)).Substring(0, 5);
						}
						IL_125:
						num2 = 14;
						text2 = o__Oo__OOO0_.oo00__O0_._oO.(text2, "API", a_);
					}
					IL_138:
					num2 = 15;
					text = text + text2 + "\r\n";
					IL_14B:
					num2 = 16;
				}
				IL_15F:
				num2 = 17;
				if (Ooo_.O._00o.(text, "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true, "", true) == null)
				{
					goto IL_1D8;
				}
				IL_18B:
				num2 = 18;
				string file = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Public.dll";
				IL_1AE:
				num2 = 19;
				if (!OO_00oOO.FileSys.FileExists(file))
				{
					goto IL_1CE;
				}
				IL_1BF:
				num2 = 20;
				OO_00oOO.FileSys.DeleteFile(file);
				IL_1CE:
				num2 = 21;
				result = true;
				goto IL_499;
				IL_1D8:
				num2 = 23;
				result = false;
				goto IL_499;
				IL_1E2:
				num2 = 25;
				StringBuilder stringBuilder = new StringBuilder();
				IL_1EC:
				num2 = 26;
				string text3 = this.oo.00o0oo..Text;
				IL_1FC:
				num2 = 27;
				if (Operators.CompareString(text3, "", true) <= 0)
				{
					goto IL_22C;
				}
				IL_20F:
				num2 = 28;
				text3 = text3.Trim(new char[]
				{
					' ',
					'\n',
					'\r',
					'\t',
					'\u3000'
				});
				IL_22C:
				num2 = 29;
				if (Operators.CompareString(this.ooO_OO0o.0o_., "UserFunction", true) != 0)
				{
					goto IL_28E;
				}
				IL_242:
				num2 = 30;
				if (Operators.CompareString(text3, "", true) <= 0 || !text3.StartsWith("'''async", StringComparison.OrdinalIgnoreCase))
				{
					goto IL_279;
				}
				IL_264:
				num2 = 31;
				stringBuilder.Append("Public Async Function Test(ByVal Args() As Object) As Threading.Tasks.Task(Of Object)");
				goto IL_30F;
				IL_279:
				num2 = 33;
				stringBuilder.Append("Public Function Test(ByVal Args() As Object) As Object");
				goto IL_30F;
				IL_28E:
				num2 = 35;
				if (Operators.CompareString(text3, "", true) <= 0 || !text3.Trim().StartsWith("'''async", StringComparison.OrdinalIgnoreCase))
				{
					goto IL_2E3;
				}
				IL_2B5:
				num2 = 36;
				stringBuilder.Append("Public Async Sub Test(" + Ooo_.O._00o.(this.ooO_OO0o.0o_., this.Ooo.0Oo0., false) + ")");
				goto IL_30F;
				IL_2E3:
				num2 = 38;
				stringBuilder.Append("Public Sub Test(" + Ooo_.O._00o.(this.ooO_OO0o.0o_., this.Ooo.0Oo0., false) + ")");
				IL_30F:
				num2 = 39;
				stringBuilder.Append("\r\n");
				IL_31F:
				num2 = 40;
				stringBuilder.Append(text3);
				IL_32C:
				num2 = 41;
				stringBuilder.Append("\r\n");
				IL_33C:
				num2 = 42;
				stringBuilder.Append(O0__0OoOOO.o._0_.);
				IL_34C:
				num2 = 43;
				stringBuilder.Append("\r\n");
				IL_35C:
				num2 = 44;
				if (Operators.CompareString(this.ooO_OO0o.0o_., "UserFunction", true) != 0)
				{
					goto IL_384;
				}
				IL_372:
				num2 = 45;
				stringBuilder.Append("End Function");
				goto IL_394;
				IL_384:
				num2 = 47;
				stringBuilder.Append("End Sub");
				IL_394:
				num2 = 48;
				if (Ooo_.O._00o.(stringBuilder.ToString(), "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", true) != null)
				{
					goto IL_3CF;
				}
				IL_3C5:
				num2 = 49;
				result = false;
				goto IL_499;
				IL_3CF:
				num2 = 51;
				if (OO_00oOO.Forms.Count <= 12)
				{
					goto IL_494;
				}
				IL_3E3:
				num2 = 52;
				string text4 = o_0_oOO__.o0.0oO0.(1450, 50, false).Trim();
				IL_3FA:
				num2 = 53;
				string str = "";
				IL_404:
				num2 = 54;
				string str2 = "";
				IL_40E:
				num2 = 55;
				o_0_oOO__.o0.0oO0.(ref str, ref str2);
				IL_41A:
				num2 = 56;
				text4 = text4.Replace("?", "").Trim();
				IL_435:
				num2 = 57;
				if (o_0_oOO__.o__0_oo0_.o_O.() < 10)
				{
					goto IL_47A;
				}
				IL_441:
				num2 = 58;
				if (Operators.CompareString(text4, o_0_oOO__.o0.0oO0.(str + str2), true) == 0 && Operators.CompareString(o_0_oOO__.o0.0oO0.("abc"), "6A82F2AEC603834C", true) == 0)
				{
					goto IL_494;
				}
				IL_473:
				num2 = 59;
				result = false;
				goto IL_499;
				IL_47A:
				num2 = 61;
				if (Operators.CompareString(text4, "", true) <= 0)
				{
					goto IL_494;
				}
				IL_48D:
				num2 = 62;
				result = false;
				goto IL_499;
				IL_494:
				num2 = 63;
				result = true;
				IL_499:
				goto IL_5EB;
				IL_49E:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_5AC:
				goto IL_5E0;
				IL_5AE:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_5BE:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_5AE;
			}
			IL_5E0:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_5EB:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000ADB4 File Offset: 0x00008FB4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO0_.0O_oo.().oOO0._0_o0_Oo.(false);
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000ADCC File Offset: 0x00008FCC
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			if (this.OO0_.0O_oo.().OOo._0o.())
			{
				DialogResult dialogResult = MessageBox.Show("保存修改吗？", "确认", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
				if (dialogResult != DialogResult.Cancel)
				{
					if (dialogResult != DialogResult.Yes)
					{
						if (dialogResult == DialogResult.No)
						{
							base.DialogResult = DialogResult.Cancel;
						}
					}
					else if (this.ooO.0_Oo.())
					{
						this.OO0_.0O_oo.().oOO0._0_o0_Oo.(false);
						base.DialogResult = DialogResult.OK;
					}
					else
					{
						A_1.Cancel = true;
					}
				}
				else
				{
					A_1.Cancel = true;
				}
			}
			DataRow dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find("CodeEditor");
			if (dataRow == null)
			{
				dataRow = O00O0_oo_.O__o00o0.Ooo..NewRow();
				dataRow["Name"] = "CodeEditor";
				O00O0_oo_.O__o00o0.Ooo..Rows.Add(dataRow);
			}
			if (base.WindowState == FormWindowState.Normal)
			{
				dataRow["Config"] = string.Concat(new string[]
				{
					Conversions.ToString(base.Left),
					",",
					Conversions.ToString(base.Top),
					",",
					Conversions.ToString(base.Width),
					",",
					Conversions.ToString(base.Height),
					",",
					Conversions.ToString((int)this.OO0_.0O_oo.().O0O__ooo.0.().Orientation),
					",",
					Conversions.ToString(this.OO0_.0O_oo.().O0O__ooo.0.().SplitterDistance)
				});
				return;
			}
			dataRow["Config"] = Conversions.ToString((int)this.OO0_.0O_oo.().O0O__ooo.0.().Orientation) + "," + Conversions.ToString(this.OO0_.0O_oo.().O0O__ooo.0.().SplitterDistance);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000AF74 File Offset: 0x00009174
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OO_00oOO.ShowHelpWindow();
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000AF7B File Offset: 0x0000917B
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (!A_1.Shift & !A_1.Control & !A_1.Alt & A_1.KeyCode == Keys.F1)
			{
				OO_00oOO.FileSys.FileExists(Main.O0.oOO00.);
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000AFB8 File Offset: 0x000091B8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				foreach (object obj in Application.OpenForms)
				{
					Form form = (Form)obj;
					if (form is o\u3000_\u3000\u3000o)
					{
						((o\u3000_\u3000\u3000o)form).Ooo000oO_0._o. = true;
						form.Close();
						break;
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
			Project.CommandWindow();
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000B030 File Offset: 0x00009230
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new o\u3002\u3002\u3000\u3002\u3000\u3002().ShowDialog();
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000B03D File Offset: 0x0000923D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
			this.oo.00o0oo..Oo00_o0.OO..AssemblyReferences.Clear();
			GC.Collect();
			GC.Collect();
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000B070 File Offset: 0x00009270
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO0_.0O_oo.().O0O__ooo.0.().Orientation == Orientation.Vertical)
			{
				this.OO0_.0O_oo.().O0O__ooo.0.().Orientation = Orientation.Horizontal;
				this.o_o__OO.O.().Text = "纵向(&V)";
				this.OO0_.0O_oo.().O0O__ooo.0.().SplitterDistance = (int)Math.Round((double)this.OO0_.0O_oo.().O0O__ooo.0.().Height / 3.0 * 2.0);
				return;
			}
			this.OO0_.0O_oo.().O0O__ooo.0.().Orientation = Orientation.Vertical;
			this.o_o__OO.O.().Text = "横向(&V)";
			this.OO0_.0O_oo.().O0O__ooo.0.().SplitterDistance = (int)Math.Round((double)this.OO0_.0O_oo.().O0O__ooo.0.().Width / 2.0);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000B140 File Offset: 0x00009340
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO0_.0O_oo.().O0O__ooo.0.().Panel2Collapsed = !this.OO0_.0O_oo.().O0O__ooo.0.().Panel2Collapsed;
			if (this.OO0_.0O_oo.().O0O__ooo.0.().Panel2Collapsed)
			{
				this.OO0_.0O_oo.().Text = "显示帮助(&H)";
				return;
			}
			this.OO0_.0O_oo.().Text = "隐藏帮助(&H)";
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000B1A4 File Offset: 0x000093A4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			DataRow dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find("CodeEditor");
			if (dataRow != null)
			{
				string[] array = dataRow["Config"].ToString().Split(new char[]
				{
					','
				});
				try
				{
					if (array.Length == 2)
					{
						base.WindowState = FormWindowState.Maximized;
						if (Operators.CompareString(array[0], "1", true) == 0)
						{
							this.OO0_.0O_oo.().O0O__ooo.0.().Orientation = Orientation.Vertical;
						}
						this.OO0_.0O_oo.().O0O__ooo.0.().SplitterDistance = Conversions.ToInteger(array[1]);
					}
					else
					{
						base.SetBounds(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]), int.Parse(array[3]));
						if (Operators.CompareString(array[4], "1", true) == 0)
						{
							this.OO0_.0O_oo.().O0O__ooo.0.().Orientation = Orientation.Vertical;
						}
						this.OO0_.0O_oo.().O0O__ooo.0.().SplitterDistance = Conversions.ToInteger(array[5]);
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000B2B4 File Offset: 0x000094B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO0_.0O_oo.().o.oo000o_.().ActiveView.ExecuteEditAction(new FindAction());
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000B2D1 File Offset: 0x000094D1
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO0_.0O_oo.().o.oo000o_.().O0o.0_0.().PerformClick();
		}

		// Token: 0x0400008A RID: 138
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400008B RID: 139
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400008C RID: 140
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400008D RID: 141
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400008E RID: 142
		[CompilerGenerated]
		private o0o_O00oo_0o_ <<EMPTY_NAME>>;

		// Token: 0x0400008F RID: 143
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000090 RID: 144
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000091 RID: 145
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000092 RID: 146
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000093 RID: 147
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000094 RID: 148
		private string <<EMPTY_NAME>>;

		// Token: 0x04000095 RID: 149
		private string <<EMPTY_NAME>>;

		// Token: 0x04000096 RID: 150
		private O0__0OoOOO <<EMPTY_NAME>>;

		// Token: 0x04000097 RID: 151
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000098 RID: 152
		internal Dictionary<string, List<string>> <<EMPTY_NAME>>;

		// Token: 0x04000099 RID: 153
		internal Control <<EMPTY_NAME>>;
	}
}

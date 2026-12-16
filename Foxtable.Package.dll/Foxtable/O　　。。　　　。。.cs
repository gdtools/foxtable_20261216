using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.Syscmd;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000353 RID: 851
	[DesignerGenerated]
	internal partial class O\u3000\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002 : Form
	{
		// Token: 0x060033F4 RID: 13300 RVA: 0x00155BD4 File Offset: 0x00153DD4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0o00o_0.oo_00. != null)
				{
					this.o0o00o_0.oo_00..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x00155C14 File Offset: 0x00153E14
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oo.O__0O0o_.(new Label());
			this.oo.O__0O0o_.(new C1Button());
			this.OOo0oO___.Oo.(new C1Button());
			this.oo.O__0O0o_.(new C1NumericEdit());
			this.OOo0oO___.Oo.(new C1NumericEdit());
			this.OOo0oO___.Oo.(new Label());
			((ISupportInitialize)this.O0oo0O._Oo0o_.()).BeginInit();
			((ISupportInitialize)this.O.o0_Oo00O_o.()).BeginInit();
			base.SuspendLayout();
			this.O.o0_Oo00O_o.().AutoSize = true;
			this.O.o0_Oo00O_o.().Location = new Point(157, 35);
			this.O.o0_Oo00O_o.().Name = "Label2";
			this.O.o0_Oo00O_o.().Size = new Size(23, 12);
			this.O.o0_Oo00O_o.().TabIndex = 1;
			this.O.o0_Oo00O_o.().Text = "至:";
			this.O.o0_Oo00O_o.().Location = new Point(89, 77);
			this.O.o0_Oo00O_o.().Name = "Button1";
			this.O.o0_Oo00O_o.().Size = new Size(75, 23);
			this.O.o0_Oo00O_o.().TabIndex = 2;
			this.O.o0_Oo00O_o.().Text = "确定";
			this.O.o0_Oo00O_o.().UseVisualStyleBackColor = true;
			this.O0oo0O._Oo0o_.().DialogResult = DialogResult.Cancel;
			this.O0oo0O._Oo0o_.().Location = new Point(170, 77);
			this.O0oo0O._Oo0o_.().Name = "Button2";
			this.O0oo0O._Oo0o_.().Size = new Size(75, 23);
			this.O0oo0O._Oo0o_.().TabIndex = 3;
			this.O0oo0O._Oo0o_.().Text = "取消";
			this.O0oo0O._Oo0o_.().UseVisualStyleBackColor = true;
			this.O0oo0O._Oo0o_.().Location = new Point(14, 32);
			this.O0oo0O._Oo0o_.().Name = "C1NumericEdit1";
			this.O0oo0O._Oo0o_.().Size = new Size(137, 21);
			this.O0oo0O._Oo0o_.().TabIndex = 0;
			this.O0oo0O._Oo0o_.().Tag = null;
			this.O.o0_Oo00O_o.().Location = new Point(186, 32);
			this.O.o0_Oo00O_o.().Name = "C1NumericEdit2";
			this.O.o0_Oo00O_o.().Size = new Size(137, 21);
			this.O.o0_Oo00O_o.().TabIndex = 1;
			this.O.o0_Oo00O_o.().Tag = null;
			this.O0oo0O._Oo0o_.().AutoSize = true;
			this.O0oo0O._Oo0o_.().Location = new Point(12, 9);
			this.O0oo0O._Oo0o_.().Name = "Label1";
			this.O0oo0O._Oo0o_.().Size = new Size(41, 12);
			this.O0oo0O._Oo0o_.().TabIndex = 6;
			this.O0oo0O._Oo0o_.().Text = "Label1";
			base.AcceptButton = this.O.o0_Oo00O_o.();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.O0oo0O._Oo0o_.();
			base.ClientSize = new Size(334, 112);
			base.Controls.Add(this.O0oo0O._Oo0o_.());
			base.Controls.Add(this.O.o0_Oo00O_o.());
			base.Controls.Add(this.O0oo0O._Oo0o_.());
			base.Controls.Add(this.O0oo0O._Oo0o_.());
			base.Controls.Add(this.O.o0_Oo00O_o.());
			base.Controls.Add(this.O.o0_Oo00O_o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o....o..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "数值筛选";
			((ISupportInitialize)this.O0oo0O._Oo0o_.()).EndInit();
			((ISupportInitialize)this.O.o0_Oo00O_o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x00155FC9 File Offset: 0x001541C9
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0o00o_0.oo_00.;
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x00155FD1 File Offset: 0x001541D1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0o00o_0.oo_00. = A_0;
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x00155FDA File Offset: 0x001541DA
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo.O__0O0o_.;
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x00155FE4 File Offset: 0x001541E4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0oo0O._Oo0o_.);
			C1Button c1Button = this.oo.O__0O0o_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo.O__0O0o_. = A_0;
			c1Button = this.oo.O__0O0o_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x00156027 File Offset: 0x00154227
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOo0oO___.Oo.;
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x0015602F File Offset: 0x0015422F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OOo0oO___.Oo. = A_0;
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x00156038 File Offset: 0x00154238
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.oo.O__0O0o_.;
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x00156040 File Offset: 0x00154240
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.oo.O__0O0o_. = A_0;
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x00156049 File Offset: 0x00154249
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.O_0.O.;
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x00156051 File Offset: 0x00154251
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.O_0.O. = A_0;
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x0015605A File Offset: 0x0015425A
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0.O.;
		}

		// Token: 0x06003401 RID: 13313 RVA: 0x00156062 File Offset: 0x00154262
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0.O. = A_0;
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x0015606C File Offset: 0x0015426C
		public O\u3000\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002(Table A_0, Col A_1, bool A_2)
		{
			base.FormClosed += this.O0oo0O._Oo0o_.;
			this.oo.O__0O0o_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o0o00o_0.oo_00. = A_0;
			this.o0o00o_0.oo_00. = A_1;
			this.o0o00o_0.oo_00. = A_2;
			if (A_2)
			{
				this.O0oo0O._Oo0o_.().Text = A_1.Name + " 在以下范围之外:";
			}
			else
			{
				this.O0oo0O._Oo0o_.().Text = A_1.Name + " 在以下范围之内:";
			}
			this.O0oo0O._Oo0o_.().DataType = A_0.foxGrid.Cols[A_1.Name].DataType;
			this.O.o0_Oo00O_o.().DataType = A_0.foxGrid.Cols[A_1.Name].DataType;
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x00156148 File Offset: 0x00154348
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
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
				bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(this.o0o00o_0.oo_00.);
				IL_15:
				num2 = 3;
				if (!flag)
				{
					goto IL_36;
				}
				IL_1A:
				num2 = 4;
				string text = OooOOoOOo.O0Oo.o_0.(this.o0o00o_0.oo_00..Name, this.o0o00o_0.oo_00.);
				goto IL_54;
				IL_36:
				num2 = 6;
				text = "[" + this.o0o00o_0.oo_00..Name + "]";
				IL_54:
				num2 = 7;
				if (this.O0oo0O._Oo0o_.().Value == DBNull.Value || this.O.o0_Oo00O_o.().Value == DBNull.Value)
				{
					goto IL_158;
				}
				IL_80:
				num2 = 9;
				if (!this.o0o00o_0.oo_00.)
				{
					goto IL_E5;
				}
				IL_8B:
				num2 = 10;
				string a_ = string.Concat(new string[]
				{
					text,
					" < ",
					this.O0oo0O._Oo0o_.().Value.ToString(),
					" Or ",
					text,
					" > ",
					this.O.o0_Oo00O_o.().Value.ToString()
				});
				goto IL_13D;
				IL_E5:
				num2 = 12;
				a_ = string.Concat(new string[]
				{
					text,
					" >= ",
					this.O0oo0O._Oo0o_.().Value.ToString(),
					" And ",
					text,
					" <= ",
					this.O.o0_Oo00O_o.().Value.ToString()
				});
				IL_13D:
				num2 = 13;
				Filter.OoO.ooo0Oo_00.(this.o0o00o_0.oo_00., a_, true);
				IL_14E:
				num2 = 14;
				base.DialogResult = DialogResult.OK;
				IL_158:
				goto IL_1E6;
				IL_15D:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_1A7:
				goto IL_1DB;
				IL_1A9:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1B9:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1A9;
			}
			IL_1DB:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1E6:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003404 RID: 13316 RVA: 0x00156360 File Offset: 0x00154560
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400151F RID: 5407
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001520 RID: 5408
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001521 RID: 5409
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001522 RID: 5410
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001523 RID: 5411
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001524 RID: 5412
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04001525 RID: 5413
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001526 RID: 5414
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001527 RID: 5415
		private Col <<EMPTY_NAME>>;

		// Token: 0x04001528 RID: 5416
		private bool <<EMPTY_NAME>>;
	}
}

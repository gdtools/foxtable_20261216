using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200036C RID: 876
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O : Form
	{
		// Token: 0x060036FE RID: 14078 RVA: 0x00175775 File Offset: 0x00173975
		public o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O()
		{
			this.o0_.oO__0_o0.();
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x00175784 File Offset: 0x00173984
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_.ooo__. != null)
				{
					this.o_.ooo__..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x001757C4 File Offset: 0x001739C4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0o0o00__000._.(new ListBox());
			this.O0o0o00__000._.(new PropertyGrid());
			this.O0o0o00__000._.(new C1Button());
			this.o._oO_O__0O.(new C1Button());
			this.O0o0o00__000._.(new RichTextBox());
			this.O00O00O.o.(new C1Button());
			this.o_OO.0_.(new C1Button());
			this.O0_o0.OOO.(new C1Button());
			base.SuspendLayout();
			this.o0_.oO__0_o0.().FormattingEnabled = true;
			this.o0_.oO__0_o0.().ItemHeight = 12;
			this.o0_.oO__0_o0.().Location = new Point(12, 12);
			this.o0_.oO__0_o0.().Name = "ListBox1";
			this.o0_.oO__0_o0.().Size = new Size(201, 364);
			this.o0_.oO__0_o0.().TabIndex = 0;
			this.o0_.oO__0_o0.().Location = new Point(230, 12);
			this.o0_.oO__0_o0.().Name = "PropertyGrid1";
			this.o0_.oO__0_o0.().Size = new Size(384, 202);
			this.o0_.oO__0_o0.().TabIndex = 1;
			this.o0_.oO__0_o0.().ToolbarVisible = false;
			this.OO0.oOO___.().Location = new Point(455, 390);
			this.OO0.oOO___.().Name = "btnOK";
			this.OO0.oOO___.().Size = new Size(75, 23);
			this.OO0.oOO___.().TabIndex = 2;
			this.OO0.oOO___.().Text = "确定";
			this.OO0.oOO___.().UseVisualStyleBackColor = true;
			this.O0.0O0O_OO.().Location = new Point(536, 390);
			this.O0.0O0O_OO.().Name = "btnCancel";
			this.O0.0O0O_OO.().Size = new Size(75, 23);
			this.O0.0O0O_OO.().TabIndex = 3;
			this.O0.0O0O_OO.().Text = "取消";
			this.O0.0O0O_OO.().UseVisualStyleBackColor = true;
			this.o0_.oO__0_o0.().Location = new Point(230, 220);
			this.o0_.oO__0_o0.().Name = "RichTextBox1";
			this.o0_.oO__0_o0.().ReadOnly = true;
			this.o0_.oO__0_o0.().Size = new Size(384, 156);
			this.o0_.oO__0_o0.().TabIndex = 4;
			this.o0_.oO__0_o0.().Text = "";
			this.OOoo_O._o.().Location = new Point(12, 390);
			this.OOoo_O._o.().Name = "btnAdd";
			this.OOoo_O._o.().Size = new Size(75, 23);
			this.OOoo_O._o.().TabIndex = 5;
			this.OOoo_O._o.().Text = "增加";
			this.OOoo_O._o.().UseVisualStyleBackColor = true;
			this.O0o.O0.().Location = new Point(93, 390);
			this.O0o.O0.().Name = "btnDel";
			this.O0o.O0.().Size = new Size(75, 23);
			this.O0o.O0.().TabIndex = 6;
			this.O0o.O0.().Text = "删除";
			this.O0o.O0.().UseVisualStyleBackColor = true;
			this.O00O00O.o.().Location = new Point(174, 390);
			this.O00O00O.o.().Name = "Button1";
			this.O00O00O.o.().Size = new Size(75, 23);
			this.O00O00O.o.().TabIndex = 7;
			this.O00O00O.o.().Text = "输出代码";
			this.O00O00O.o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(626, 421);
			base.Controls.Add(this.O00O00O.o.());
			base.Controls.Add(this.O0o.O0.());
			base.Controls.Add(this.OOoo_O._o.());
			base.Controls.Add(this.o0_.oO__0_o0.());
			base.Controls.Add(this.O0.0O0O_OO.());
			base.Controls.Add(this.OO0.oOO___.());
			base.Controls.Add(this.o0_.oO__0_o0.());
			base.Controls.Add(this.o0_.oO__0_o0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.o.....";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "计划管理";
			base.ResumeLayout(false);
		}

		// Token: 0x06003701 RID: 14081 RVA: 0x00175C4F File Offset: 0x00173E4F
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o_.ooo__.;
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x00175C57 File Offset: 0x00173E57
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.o_.ooo__. = A_0;
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x00175C60 File Offset: 0x00173E60
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.o_.ooo__.;
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x00175C68 File Offset: 0x00173E68
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			this.o_.ooo__. = A_0;
		}

		// Token: 0x06003705 RID: 14085 RVA: 0x00175C71 File Offset: 0x00173E71
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o0o00__000._.;
		}

		// Token: 0x06003706 RID: 14086 RVA: 0x00175C79 File Offset: 0x00173E79
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O0o0o00__000._. = A_0;
		}

		// Token: 0x06003707 RID: 14087 RVA: 0x00175C82 File Offset: 0x00173E82
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.o000O.;
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x00175C8A File Offset: 0x00173E8A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o.o000O. = A_0;
		}

		// Token: 0x06003709 RID: 14089 RVA: 0x00175C93 File Offset: 0x00173E93
		[CompilerGenerated]
		internal virtual RichTextBox <<EMPTY_NAME>>()
		{
			return this.o_.ooo__.;
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x00175C9B File Offset: 0x00173E9B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RichTextBox A_0)
		{
			this.o_.ooo__. = A_0;
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x00175CA4 File Offset: 0x00173EA4
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.O00oOO_o0o0.;
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x00175CAC File Offset: 0x00173EAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o.O00oOO_o0o0. = A_0;
		}

		// Token: 0x0600370D RID: 14093 RVA: 0x00175CB5 File Offset: 0x00173EB5
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_o0.OOO.;
		}

		// Token: 0x0600370E RID: 14094 RVA: 0x00175CBD File Offset: 0x00173EBD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O0_o0.OOO. = A_0;
		}

		// Token: 0x0600370F RID: 14095 RVA: 0x00175CC6 File Offset: 0x00173EC6
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0O_oOoOOOo._O.;
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x00175CCE File Offset: 0x00173ECE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o0O_oOoOOOo._O. = A_0;
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x00175CD7 File Offset: 0x00173ED7
		[CompilerGenerated]
		private virtual CurrencyManager <<EMPTY_NAME>>()
		{
			return this.o_.ooo__.;
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x00175CDF File Offset: 0x00173EDF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CurrencyManager A_0)
		{
			this.o_.ooo__. = A_0;
		}

		// Token: 0x040016A5 RID: 5797
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040016A6 RID: 5798
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x040016A7 RID: 5799
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x040016A8 RID: 5800
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016A9 RID: 5801
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016AA RID: 5802
		[CompilerGenerated]
		private RichTextBox <<EMPTY_NAME>>;

		// Token: 0x040016AB RID: 5803
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016AC RID: 5804
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016AD RID: 5805
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016AE RID: 5806
		private DataView <<EMPTY_NAME>>;

		// Token: 0x040016AF RID: 5807
		[CompilerGenerated]
		private CurrencyManager <<EMPTY_NAME>>;

		// Token: 0x040016B0 RID: 5808
		internal bool <<EMPTY_NAME>>;
	}
}

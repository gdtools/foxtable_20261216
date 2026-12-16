using System;
using System.Collections;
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
	// Token: 0x0200037F RID: 895
	[DesignerGenerated]
	internal partial class O\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002 : Form
	{
		// Token: 0x060039C7 RID: 14791 RVA: 0x0019D778 File Offset: 0x0019B978
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OOOoOo.O. != null)
				{
					this.OOOoOo.O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x0019D7B8 File Offset: 0x0019B9B8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o0___.o0_.(new Label());
			this.OOOoOo.O.(new C1TextBox());
			this.o0___.o0_.(new C1Button());
			this.OoO_.oo.(new C1Button());
			base.SuspendLayout();
			this.o0___.o0_.().AutoSize = true;
			this.o0___.o0_.().Location = new Point(12, 12);
			this.o0___.o0_.().Name = "Label1";
			this.o0___.o0_.().Size = new Size(179, 12);
			this.o0___.o0_.().TabIndex = 0;
			this.o0___.o0_.().Text = "请输入用户分组名称，每行一个:";
			this.o0___.o0_.().Location = new Point(14, 30);
			this.o0___.o0_.().Multiline = true;
			this.o0___.o0_.().Name = "TextBox1";
			this.o0___.o0_.().Size = new Size(277, 238);
			this.o0___.o0_.().TabIndex = 1;
			this.OoO_.oo.().DialogResult = DialogResult.OK;
			this.OoO_.oo.().Location = new Point(74, 285);
			this.OoO_.oo.().Name = "Button1";
			this.OoO_.oo.().Size = new Size(75, 23);
			this.OoO_.oo.().TabIndex = 2;
			this.OoO_.oo.().Text = "确定";
			this.OoO_.oo.().UseVisualStyleBackColor = true;
			this.o0___.o0_.().DialogResult = DialogResult.Cancel;
			this.o0___.o0_.().Location = new Point(155, 285);
			this.o0___.o0_.().Name = "Button2";
			this.o0___.o0_.().Size = new Size(75, 23);
			this.o0___.o0_.().TabIndex = 3;
			this.o0___.o0_.().Text = "取消";
			this.o0___.o0_.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(305, 322);
			base.Controls.Add(this.o0___.o0_.());
			base.Controls.Add(this.OoO_.oo.());
			base.Controls.Add(this.o0___.o0_.());
			base.Controls.Add(this.o0___.o0_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o0...o..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "预定义用户分组";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060039C9 RID: 14793 RVA: 0x0019DA53 File Offset: 0x0019BC53
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOOoOo.O.;
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x0019DA5B File Offset: 0x0019BC5B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOOoOo.O. = A_0;
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x0019DA64 File Offset: 0x0019BC64
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OOOoOo.O.;
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x0019DA6C File Offset: 0x0019BC6C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OOOoOo.O. = A_0;
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x0019DA75 File Offset: 0x0019BC75
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOOoOo.O.;
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x0019DA80 File Offset: 0x0019BC80
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0._000OOOO_O.);
			C1Button ooooOo.O. = this.OOOoOo.O.;
			if (ooooOo.O. != null)
			{
				ooooOo.O..Click -= value;
			}
			this.OOOoOo.O. = A_0;
			ooooOo.O. = this.OOOoOo.O.;
			if (ooooOo.O. != null)
			{
				ooooOo.O..Click += value;
			}
		}

		// Token: 0x060039CF RID: 14799 RVA: 0x0019DAC3 File Offset: 0x0019BCC3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oooo_0_.__.;
		}

		// Token: 0x060039D0 RID: 14800 RVA: 0x0019DACB File Offset: 0x0019BCCB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oooo_0_.__. = A_0;
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x0019DAD4 File Offset: 0x0019BCD4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				foreach (object obj in this.OOOoOo.O..Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!dataRow.IsNull("Type") && Conversions.ToInteger(dataRow["Type"]) == (int)this.OOOoOo.O.)
					{
						this.OOOoOo.O. = dataRow;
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
			if (this.OOOoOo.O. == null)
			{
				this.OOOoOo.O. = this.OOOoOo.O..NewRow();
				this.OOOoOo.O.["Name"] = Enum.GetName(typeof(UserTypeEnum), this.OOOoOo.O.);
				this.OOOoOo.O.["Type"] = this.OOOoOo.O.;
				this.OOOoOo.O..Rows.Add(this.OOOoOo.O.);
			}
			if (!this.OOOoOo.O..IsNull("Config"))
			{
				this.o0___.o0_.().Value = Conversions.ToString(this.OOOoOo.O.["Config"]);
			}
			if (this.OOOoOo.O. == UserTypeEnum.Roles)
			{
				this.Text = "预定义用户角色";
				this.o0___.o0_.().Text = "请输入用户角色，每行一个:";
			}
		}

		// Token: 0x060039D2 RID: 14802 RVA: 0x0019DC28 File Offset: 0x0019BE28
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OOOoOo.O.["Config"] = this.o0___.o0_.().Text.Trim();
			OooOOoOOo.OoO_0_OoO_._.(this.OOOoOo.O., true);
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x0019DC58 File Offset: 0x0019BE58
		public O\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002(UserTypeEnum A_0, DataTable A_1)
		{
			base.Load += this.OoO_.oo.;
			base.FormClosed += this.o0___.o0_.;
			this.OOOoOo.O. = null;
			this.o0___.o0_.();
			this.OOOoOo.O. = A_0;
			this.OOOoOo.O. = A_1;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060039D4 RID: 14804 RVA: 0x0019DCBF File Offset: 0x0019BEBF
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040017AA RID: 6058
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040017AB RID: 6059
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017AC RID: 6060
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040017AD RID: 6061
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017AE RID: 6062
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017AF RID: 6063
		private UserTypeEnum <<EMPTY_NAME>>;

		// Token: 0x040017B0 RID: 6064
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x040017B1 RID: 6065
		private DataRow <<EMPTY_NAME>>;
	}
}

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
	// Token: 0x0200036F RID: 879
	[DesignerGenerated]
	internal partial class O\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002 : Form
	{
		// Token: 0x06003759 RID: 14169 RVA: 0x00178050 File Offset: 0x00176250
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

		// Token: 0x0600375A RID: 14170 RVA: 0x00178090 File Offset: 0x00176290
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

		// Token: 0x0600375B RID: 14171 RVA: 0x0017832B File Offset: 0x0017652B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOOoOo.O.;
		}

		// Token: 0x0600375C RID: 14172 RVA: 0x00178333 File Offset: 0x00176533
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOOoOo.O. = A_0;
		}

		// Token: 0x0600375D RID: 14173 RVA: 0x0017833C File Offset: 0x0017653C
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OOOoOo.O.;
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x00178344 File Offset: 0x00176544
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OOOoOo.O. = A_0;
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x0017834D File Offset: 0x0017654D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOOoOo.O.;
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x00178358 File Offset: 0x00176558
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

		// Token: 0x06003761 RID: 14177 RVA: 0x0017839B File Offset: 0x0017659B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oooo_0_.__.;
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x001783A3 File Offset: 0x001765A3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oooo_0_.__. = A_0;
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x001783AC File Offset: 0x001765AC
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

		// Token: 0x06003764 RID: 14180 RVA: 0x00178500 File Offset: 0x00176700
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OOOoOo.O.["Config"] = this.o0___.o0_.().Text.Trim();
			OooOOoOOo.OoO_0_OoO_._.(this.OOOoOo.O., true);
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x00178530 File Offset: 0x00176730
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

		// Token: 0x06003766 RID: 14182 RVA: 0x00178597 File Offset: 0x00176797
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040016D1 RID: 5841
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040016D2 RID: 5842
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040016D3 RID: 5843
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040016D4 RID: 5844
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016D5 RID: 5845
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016D6 RID: 5846
		private UserTypeEnum <<EMPTY_NAME>>;

		// Token: 0x040016D7 RID: 5847
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x040016D8 RID: 5848
		private DataRow <<EMPTY_NAME>>;
	}
}

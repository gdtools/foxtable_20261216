using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000062 RID: 98
	[DesignerGenerated]
	internal partial class o\u3002\u3000\u3000 : Form
	{
		// Token: 0x06000337 RID: 823 RVA: 0x00009B44 File Offset: 0x00007D44
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O00OO0_O.__. != null)
				{
					this.O00OO0_O.__..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00009B84 File Offset: 0x00007D84
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.Oo._0.(new C1TextBox());
			this.O0O_oO0ooO0.O.(new C1Button());
			this.O00._O0.(new C1Button());
			this.Oo._0.(new Label());
			this.Oo._0.(new C1Button());
			((ISupportInitialize)this.Oo._0.()).BeginInit();
			((ISupportInitialize)this.Oo_oo.o.()).BeginInit();
			((ISupportInitialize)this.OO_0O.oo_0_.()).BeginInit();
			((ISupportInitialize)this.Oo0_OOo_o__.oo.()).BeginInit();
			base.SuspendLayout();
			this.Oo._0.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.Oo._0.().Location = new Point(12, 39);
			this.Oo._0.().Multiline = true;
			this.Oo._0.().Name = "TextBox1";
			this.Oo._0.().ScrollBars = ScrollBars.Vertical;
			this.Oo._0.().Size = new Size(417, 253);
			this.Oo._0.().TabIndex = 0;
			this.Oo._0.().Tag = null;
			this.Oo_oo.o.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.Oo_oo.o.().DialogResult = DialogResult.OK;
			this.Oo_oo.o.().Location = new Point(273, 307);
			this.Oo_oo.o.().Name = "btnAccept";
			this.Oo_oo.o.().Size = new Size(75, 23);
			this.Oo_oo.o.().TabIndex = 2;
			this.Oo_oo.o.().Text = "确定";
			this.Oo_oo.o.().UseVisualStyleBackColor = true;
			this.OO_0O.oo_0_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.OO_0O.oo_0_.().DialogResult = DialogResult.OK;
			this.OO_0O.oo_0_.().Location = new Point(354, 307);
			this.OO_0O.oo_0_.().Name = "btnCancel";
			this.OO_0O.oo_0_.().Size = new Size(75, 23);
			this.OO_0O.oo_0_.().TabIndex = 3;
			this.OO_0O.oo_0_.().Text = "取消";
			this.OO_0O.oo_0_.().UseVisualStyleBackColor = true;
			this.Oo_oo.o.().AutoSize = true;
			this.Oo_oo.o.().Location = new Point(10, 19);
			this.Oo_oo.o.().Name = "Label1";
			this.Oo_oo.o.().Size = new Size(155, 12);
			this.Oo_oo.o.().TabIndex = 5;
			this.Oo_oo.o.().Text = "请输入列表项目，每行一个:";
			this.Oo0_OOo_o__.oo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.Oo0_OOo_o__.oo.().Location = new Point(12, 307);
			this.Oo0_OOo_o__.oo.().Name = "Button1";
			this.Oo0_OOo_o__.oo.().Size = new Size(106, 23);
			this.Oo0_OOo_o__.oo.().TabIndex = 1;
			this.Oo0_OOo_o__.oo.().Text = "从数据表提取";
			this.Oo0_OOo_o__.oo.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(443, 342);
			base.Controls.Add(this.Oo0_OOo_o__.oo.());
			base.Controls.Add(this.Oo_oo.o.());
			base.Controls.Add(this.OO_0O.oo_0_.());
			base.Controls.Add(this.Oo_oo.o.());
			base.Controls.Add(this.Oo._0.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmComboListEditor";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "列表项目";
			((ISupportInitialize)this.Oo._0.()).EndInit();
			((ISupportInitialize)this.Oo_oo.o.()).EndInit();
			((ISupportInitialize)this.OO_0O.oo_0_.()).EndInit();
			((ISupportInitialize)this.Oo0_OOo_o__.oo.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00009F36 File Offset: 0x00008136
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O00OO0_O.__.;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00009F3E File Offset: 0x0000813E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O00OO0_O.__. = A_0;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00009F47 File Offset: 0x00008147
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo._0.;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00009F4F File Offset: 0x0000814F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo._0. = A_0;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00009F58 File Offset: 0x00008158
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0o.___.;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00009F60 File Offset: 0x00008160
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o0o.___. = A_0;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00009F69 File Offset: 0x00008169
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O00OO0_O.__.;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00009F71 File Offset: 0x00008171
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O00OO0_O.__. = A_0;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00009F7A File Offset: 0x0000817A
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo___0o_ooo_.O.;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00009F84 File Offset: 0x00008184
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo_oo.o.);
			C1Button oo___0o_ooo_.O. = this.Oo___0o_ooo_.O.;
			if (oo___0o_ooo_.O. != null)
			{
				oo___0o_ooo_.O..Click -= value;
			}
			this.Oo___0o_ooo_.O. = A_0;
			oo___0o_ooo_.O. = this.Oo___0o_ooo_.O.;
			if (oo___0o_ooo_.O. != null)
			{
				oo___0o_ooo_.O..Click += value;
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00009FC7 File Offset: 0x000081C7
		public o\u3002\u3000\u3000()
		{
			base.FormClosed += this.Oo_oo.o.;
			this.Oo._0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00009FFC File Offset: 0x000081FC
		// (set) Token: 0x06000345 RID: 837 RVA: 0x0000A07C File Offset: 0x0000827C
		internal string Value
		{
			get
			{
				string text = "";
				foreach (string text2 in this.Oo._0.().Lines)
				{
					if (Operators.CompareString(text2, "", true) != 0)
					{
						if (Operators.CompareString(text, "", true) > 0 && !text.EndsWith("|") && !text2.StartsWith("|"))
						{
							text += "|";
						}
						text += text2;
					}
				}
				return text;
			}
			set
			{
				string[] array = value.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length > 0)
				{
					int num = array.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						this.Oo._0.().AppendText(array[i]);
						this.Oo._0.().AppendText("\r\n");
					}
				}
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000A0D4 File Offset: 0x000082D4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O\u3002\u3000\u3002\u3000 o_u3002_u3000_u3002_u = new O\u3002\u3000\u3002\u3000();
			if (o_u3002_u3000_u3002_u.ShowDialog() == DialogResult.OK)
			{
				List<string> uniqueValues = OO_00oOO.DataTables[o_u3002_u3000_u3002_u.o0__.__.().SelectedItem.ToString()].GetUniqueValues("", o_u3002_u3000_u3002_u.O0OOO0O_._0___.().SelectedItem.ToString());
				StringBuilder stringBuilder = new StringBuilder();
				try
				{
					foreach (string value in uniqueValues)
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append("\r\n");
						}
						stringBuilder.Append(value);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				this.Oo._0.().Value = stringBuilder.ToString();
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000A198 File Offset: 0x00008398
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000091 RID: 145
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000092 RID: 146
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000093 RID: 147
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000094 RID: 148
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000095 RID: 149
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000096 RID: 150
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}

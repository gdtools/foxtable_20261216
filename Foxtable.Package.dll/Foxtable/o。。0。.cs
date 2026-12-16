using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200025C RID: 604
	[DesignerGenerated]
	internal partial class o\u3002\u30020\u3002\u3000\u3000\u3000 : o\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000
	{
		// Token: 0x06001C37 RID: 7223 RVA: 0x000B280C File Offset: 0x000B0A0C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_oO_.o_0_O. != null)
				{
					this.o_oO_.o_0_O..Dispose();
				}
			}
			finally
			{
				base.oo.ooO__oo00__.(A_0);
			}
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x000B284C File Offset: 0x000B0A4C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_oO_.o_0_O.(new C1Button());
			this.Oo0.O_O0o_.(new C1Button());
			this.o_o_0Ooo.O0oo.(new C1Button());
			base.SuspendLayout();
			this.Oo0.O_O0o_.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.Oo0.O_O0o_.().Location = new Point(283, 383);
			this.Oo0.O_O0o_.().Name = "btnSaveAs";
			this.Oo0.O_O0o_.().Size = new Size(90, 23);
			this.Oo0.O_O0o_.().TabIndex = 16;
			this.Oo0.O_O0o_.().Text = "另存为";
			this.Oo0.O_O0o_.().UseVisualStyleBackColor = true;
			this.oo__0O_O.o.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.oo__0O_O.o.().Location = new Point(283, 327);
			this.oo__0O_O.o.().Name = "btnOpen";
			this.oo__0O_O.o.().Size = new Size(90, 23);
			this.oo__0O_O.o.().TabIndex = 14;
			this.oo__0O_O.o.().Text = "打开";
			this.oo__0O_O.o.().UseVisualStyleBackColor = true;
			this.O0OooOoOO_O.o.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.O0OooOoOO_O.o.().Location = new Point(282, 355);
			this.O0OooOoOO_O.o.().Name = "btnSave";
			this.O0OooOoOO_O.o.().Size = new Size(91, 23);
			this.O0OooOoOO_O.o.().TabIndex = 15;
			this.O0OooOoOO_O.o.().Text = "保存";
			this.O0OooOoOO_O.o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(384, 418);
			base.Controls.Add(this.Oo0.O_O0o_.());
			base.Controls.Add(this.oo__0O_O.o.());
			base.Controls.Add(this.O0OooOoOO_O.o.());
			base.Name = "o00.o...";
			this.Text = "目录树编辑器";
			base.Controls.SetChildIndex(this.O0OooOoOO_O.o.(), 0);
			base.Controls.SetChildIndex(this.oo__0O_O.o.(), 0);
			base.Controls.SetChildIndex(this.Oo0.O_O0o_.(), 0);
			base.ResumeLayout(false);
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x000B2A93 File Offset: 0x000B0C93
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_oO_.o_0_O.;
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x000B2A9C File Offset: 0x000B0C9C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0OooOoOO_O.o.);
			C1Button c1Button = this.o_oO_.o_0_O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_oO_.o_0_O. = A_0;
			c1Button = this.o_oO_.o_0_O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x000B2ADF File Offset: 0x000B0CDF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_o_0Ooo.O0oo.;
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x000B2AE8 File Offset: 0x000B0CE8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.0_oO.);
			C1Button c1Button = this.o_o_0Ooo.O0oo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_o_0Ooo.O0oo. = A_0;
			c1Button = this.o_o_0Ooo.O0oo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x000B2B2B File Offset: 0x000B0D2B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0.O_O0o_.;
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x000B2B34 File Offset: 0x000B0D34
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo__0O_O.o.);
			C1Button oo0.O_O0o_. = this.Oo0.O_O0o_.;
			if (oo0.O_O0o_. != null)
			{
				oo0.O_O0o_..Click -= value;
			}
			this.Oo0.O_O0o_. = A_0;
			oo0.O_O0o_. = this.Oo0.O_O0o_.;
			if (oo0.O_O0o_. != null)
			{
				oo0.O_O0o_..Click += value;
			}
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x000B2B78 File Offset: 0x000B0D78
		public o\u3002\u30020\u3002\u3000\u3000\u3000()
		{
			base.FormClosing += this.O0OooOoOO_O.o.;
			base.FormClosed += this.O0OooOoOO_O.o.;
			this.o_oO_.o_0_O.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "Office2013Green");
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x000B2BCC File Offset: 0x000B0DCC
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			if (this.OoO.o0oo.)
			{
				DialogResult dialogResult = MessageBox.Show("是否保存修改?", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
				if (dialogResult == DialogResult.Yes)
				{
					this.O0OooOoOO_O.o.().PerformClick();
					if (this.OoO.o0oo.)
					{
						A_1.Cancel = true;
						return;
					}
					base.DialogResult = DialogResult.OK;
					return;
				}
				else if (dialogResult == DialogResult.Cancel)
				{
					A_1.Cancel = true;
				}
			}
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x000B2C28 File Offset: 0x000B0E28
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OoO.o0oo.)
			{
				DialogResult dialogResult = MessageBox.Show("是否保存修改?", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
				if (dialogResult == DialogResult.Yes)
				{
					this.O0OooOoOO_O.o.().PerformClick();
					if (this.OoO.o0oo.)
					{
						return;
					}
				}
				else if (dialogResult == DialogResult.Cancel)
				{
					return;
				}
			}
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "目录树文件(*.foxtr)|*.foxtr";
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) != 0)
			{
				openFileDialog.InitialDirectory = OO_00oOO.ProjectPath + "\\Attachments";
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				this.OoO.o0oo..Load(openFileDialog.FileName);
				this.OoO.o0oo. = openFileDialog.FileName;
				if (this.Oo._oo.().Nodes.Count > 0)
				{
					this.Oo._oo.().SelectedNode = this.Oo._oo.().Nodes[0];
					this.Oo._oo.().Focus();
				}
			}
			this.OoO.o0oo. = false;
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x000B2D10 File Offset: 0x000B0F10
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.OoO.o0oo., "", true) == 0)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "目录树文件(*.foxtr)|*.foxtr";
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					this.OoO.o0oo. = saveFileDialog.FileName;
				}
			}
			if (Operators.CompareString(this.OoO.o0oo., "", true) > 0)
			{
				this.OoO.o0oo..Save(this.OoO.o0oo., false);
				this.OoO.o0oo. = false;
			}
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x000B2D84 File Offset: 0x000B0F84
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "目录树文件(*.foxtr)|*.foxtr";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				this.OoO.o0oo. = saveFileDialog.FileName;
				this.OoO.o0oo..Save(this.OoO.o0oo., false);
				this.OoO.o0oo. = false;
			}
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x000B2DD0 File Offset: 0x000B0FD0
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000C05 RID: 3077
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000C06 RID: 3078
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000C07 RID: 3079
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000C08 RID: 3080
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}

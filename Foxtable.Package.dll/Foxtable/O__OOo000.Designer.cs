using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using C1.Win.C1Gauge;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000138 RID: 312
	[DesignerGenerated]
	internal class O__OOo000 : UserControl
	{
		// Token: 0x06000F25 RID: 3877 RVA: 0x00067C9D File Offset: 0x00065E9D
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.oO0_.O0. != null)
			{
				this.oO0_.O0..Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x00067CBC File Offset: 0x00065EBC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Name = "GaugesOperator";
			base.Size = new Size(9, 9);
			base.ResumeLayout(false);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00067D0C File Offset: 0x00065F0C
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.oO0_.O0.;
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00067D14 File Offset: 0x00065F14
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.oO0_.O0. = A_0;
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00067D20 File Offset: 0x00065F20
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.oO0_.O0.;
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x00067D34 File Offset: 0x00065F34
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.Oo_oO0.o.);
				ToolStripMenuItem toolStripMenuItem = this.oO0_.O0.;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						toolStripMenuItem.Click -= value;
						num = 1;
						continue;
					case 1:
						goto IL_62;
					case 2:
						return;
					case 3:
						if (true)
						{
						}
						if (toolStripMenuItem != null)
						{
							num = 0;
							continue;
						}
						goto IL_62;
					case 4:
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						return;
					case 5:
						toolStripMenuItem.Click += value;
						num = 2;
						continue;
					}
					break;
					IL_62:
					this.oO0_.O0. = A_0;
					toolStripMenuItem = this.oO0_.O0.;
					num = 4;
				}
			}
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x00067DE0 File Offset: 0x00065FE0
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.Oo_oO0.o.;
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x00067DF4 File Offset: 0x00065FF4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oO0_.O0.);
				ToolStripMenuItem oo_oO0.o. = this.Oo_oO0.o.;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						oo_oO0.o..Click += value;
						num = 3;
						continue;
					case 1:
						if (oo_oO0.o. != null)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						if (oo_oO0.o. != null)
						{
							if (true)
							{
							}
							num = 4;
							continue;
						}
						goto IL_62;
					case 3:
						return;
					case 4:
						oo_oO0.o..Click -= value;
						num = 5;
						continue;
					case 5:
						goto IL_62;
					}
					break;
					IL_62:
					this.Oo_oO0.o. = A_0;
					oo_oO0.o. = this.Oo_oO0.o.;
					num = 1;
				}
			}
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00067EA0 File Offset: 0x000660A0
		public O__OOo000()
		{
			base.MouseDown += this.oO0Oo0oOo.0ooO.;
			base.ParentChanged += this.O0o_Oo0._o.;
			this.oO0_.O0.();
			this.oO0_.O0.(new ContextMenuStrip());
			this.Oo_oO0.o.(new ToolStripMenuItem("保存为模板(&S)..."));
			this.oO0_.O0.(new ToolStripMenuItem("从模板生成(&L)..."));
			this.oO0Oo0oOo.0ooO.().Items.AddRange(new ToolStripItem[]
			{
				this.O0_O00.oO.(),
				this.oO0Oo0oOo.0ooO.()
			});
			this.BackgroundImage = OO_00oOO.GetImage("Operator.ico");
			this.BackgroundImageLayout = ImageLayout.Center;
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00067F47 File Offset: 0x00066147
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.oO0Oo0oOo.0ooO.().Show(this, A_1.X, A_1.Y);
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x00067F64 File Offset: 0x00066164
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Location = new Point(base.Parent.Width - base.Width - 4, base.Parent.Height - base.Height - 4);
			this.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.BackColor = ((ControlHolder)base.Parent).ChildControl.BackColor;
			base.BringToFront();
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00067FD0 File Offset: 0x000661D0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "仪表模板|*.gauge.xml";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				C1Gauge c1Gauge = (C1Gauge)((ControlHolder)base.Parent).ChildControl;
				MemoryStream memoryStream = new MemoryStream();
				c1Gauge.Save(memoryStream, Encoding.UTF8);
				string @string = Encoding.UTF8.GetString(memoryStream.ToArray(), 3, (int)memoryStream.Length - 3);
				memoryStream.Dispose();
				OO_00oOO.FileSys.WriteAllText(saveFileDialog.FileName, Regex.Replace(@string, "\\sviewTag=\"\\w+\"", ""), false);
			}
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00068064 File Offset: 0x00066264
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "仪表模板|*.gauge.xml";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				((C1Gauge)((ControlHolder)base.Parent).ChildControl).Load(openFileDialog.FileName);
			}
		}

		// Token: 0x040005D4 RID: 1492
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040005D5 RID: 1493
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x040005D6 RID: 1494
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x040005D7 RID: 1495
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;
	}
}

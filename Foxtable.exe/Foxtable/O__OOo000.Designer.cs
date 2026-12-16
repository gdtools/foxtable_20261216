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
	// Token: 0x02000145 RID: 325
	[DesignerGenerated]
	internal class O__OOo000 : UserControl
	{
		// Token: 0x0600102B RID: 4139 RVA: 0x0007D0D1 File Offset: 0x0007B2D1
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.oO0_.O0. != null)
			{
				this.oO0_.O0..Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x0007D0F0 File Offset: 0x0007B2F0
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

		// Token: 0x0600102D RID: 4141 RVA: 0x0007D140 File Offset: 0x0007B340
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.oO0_.O0.;
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0007D148 File Offset: 0x0007B348
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.oO0_.O0. = A_0;
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0007D154 File Offset: 0x0007B354
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.oO0_.O0.;
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x0007D168 File Offset: 0x0007B368
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.Oo_oO0.o.);
				ToolStripMenuItem toolStripMenuItem = this.oO0_.O0.;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						goto IL_62;
					case 1:
						if (toolStripMenuItem != null)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						goto IL_62;
					case 3:
						toolStripMenuItem.Click += value;
						num = 4;
						continue;
					case 4:
						return;
					case 5:
						toolStripMenuItem.Click -= value;
						num = 2;
						continue;
					}
					break;
					IL_62:
					this.oO0_.O0. = A_0;
					toolStripMenuItem = this.oO0_.O0.;
					num = 1;
				}
			}
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x0007D214 File Offset: 0x0007B414
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.Oo_oO0.o.;
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0007D228 File Offset: 0x0007B428
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oO0_.O0.);
				ToolStripMenuItem oo_oO0.o. = this.Oo_oO0.o.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_62;
					case 1:
						if (oo_oO0.o. != null)
						{
							if (true)
							{
							}
							num = 5;
							continue;
						}
						goto IL_62;
					case 2:
						if (oo_oO0.o. != null)
						{
							num = 3;
							continue;
						}
						return;
					case 3:
						oo_oO0.o..Click += value;
						num = 4;
						continue;
					case 4:
						return;
					case 5:
						oo_oO0.o..Click -= value;
						num = 0;
						continue;
					}
					break;
					IL_62:
					this.Oo_oO0.o. = A_0;
					oo_oO0.o. = this.Oo_oO0.o.;
					num = 2;
				}
			}
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x0007D2D4 File Offset: 0x0007B4D4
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

		// Token: 0x06001034 RID: 4148 RVA: 0x0007D37B File Offset: 0x0007B57B
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.oO0Oo0oOo.0ooO.().Show(this, A_1.X, A_1.Y);
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x0007D398 File Offset: 0x0007B598
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Location = new Point(base.Parent.Width - base.Width - 4, base.Parent.Height - base.Height - 4);
			this.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.BackColor = ((ControlHolder)base.Parent).ChildControl.BackColor;
			base.BringToFront();
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x0007D404 File Offset: 0x0007B604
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

		// Token: 0x06001037 RID: 4151 RVA: 0x0007D498 File Offset: 0x0007B698
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "仪表模板|*.gauge.xml";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				((C1Gauge)((ControlHolder)base.Parent).ChildControl).Load(openFileDialog.FileName);
			}
		}

		// Token: 0x04000648 RID: 1608
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000649 RID: 1609
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x0400064A RID: 1610
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x0400064B RID: 1611
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;
	}
}

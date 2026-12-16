using System;
using System.Collections.Generic;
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
	// Token: 0x020000A2 RID: 162
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class o\u3002\u3002\u30000\u3000 : Form
	{
		// Token: 0x06000608 RID: 1544 RVA: 0x0001FCD4 File Offset: 0x0001DED4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O0O_o0.o_OO. != null)
				{
					this.O0O_o0.o_OO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001FD14 File Offset: 0x0001DF14
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OoO_0o_0_.o.(new Label());
			this.o_o_0.oOoOo_.(new Label());
			this.OoO0O.0__0O.(new C1TextBox());
			this.oo._oOO_0.(new C1TextBox());
			this.OoO_0o_0_.o.(new C1Button());
			this.o_o_0.oOoOo_.(new C1Button());
			this.oo0o_0oO_.0.(new C1TextBox());
			this.oO0.ooo.(new Label());
			((ISupportInitialize)this.OoO_0o_0_.o.()).BeginInit();
			((ISupportInitialize)this.oO0.ooo.()).BeginInit();
			((ISupportInitialize)this.o0.O0_oO.()).BeginInit();
			((ISupportInitialize)this.o__0O.0o.()).BeginInit();
			((ISupportInitialize)this.o_o_0.oOoOo_.()).BeginInit();
			base.SuspendLayout();
			this.o0.O0_oO.().AutoSize = true;
			this.o0.O0_oO.().Location = new Point(28, 21);
			this.o0.O0_oO.().Name = "lblKey";
			this.o0.O0_oO.().Size = new Size(47, 12);
			this.o0.O0_oO.().TabIndex = 0;
			this.o0.O0_oO.().Text = "键值列:";
			this.O__o.0Ooooo.().AutoSize = true;
			this.O__o.0Ooooo.().Location = new Point(28, 86);
			this.O__o.0Ooooo.().Name = "lblCapttion";
			this.O__o.0Ooooo.().Size = new Size(47, 12);
			this.O__o.0Ooooo.().TabIndex = 1;
			this.O__o.0Ooooo.().Text = "标题列:";
			this.OoO_0o_0_.o.().Location = new Point(30, 45);
			this.OoO_0o_0_.o.().Name = "txtKey";
			this.OoO_0o_0_.o.().Size = new Size(270, 19);
			this.OoO_0o_0_.o.().TabIndex = 0;
			this.OoO_0o_0_.o.().Tag = null;
			this.oO0.ooo.().Location = new Point(30, 110);
			this.oO0.ooo.().Name = "txtCaption";
			this.oO0.ooo.().Size = new Size(270, 19);
			this.oO0.ooo.().TabIndex = 1;
			this.oO0.ooo.().Tag = null;
			this.o0.O0_oO.().Location = new Point(78, 218);
			this.o0.O0_oO.().Name = "C1Button1";
			this.o0.O0_oO.().Size = new Size(75, 24);
			this.o0.O0_oO.().TabIndex = 3;
			this.o0.O0_oO.().Text = "确定";
			this.o0.O0_oO.().UseVisualStyleBackColor = true;
			this.o__0O.0o.().DialogResult = DialogResult.Cancel;
			this.o__0O.0o.().Location = new Point(176, 218);
			this.o__0O.0o.().Name = "C1Button2";
			this.o__0O.0o.().Size = new Size(75, 24);
			this.o__0O.0o.().TabIndex = 4;
			this.o__0O.0o.().Text = "取消";
			this.o__0O.0o.().UseVisualStyleBackColor = true;
			this.o_o_0.oOoOo_.().DataType = typeof(double);
			this.o_o_0.oOoOo_.().Location = new Point(30, 175);
			this.o_o_0.oOoOo_.().Name = "txtValue";
			this.o_o_0.oOoOo_.().Size = new Size(270, 19);
			this.o_o_0.oOoOo_.().TabIndex = 2;
			this.o_o_0.oOoOo_.().Tag = null;
			this.o__0O.0o.().AutoSize = true;
			this.o__0O.0o.().Location = new Point(28, 151);
			this.o__0O.0o.().Name = "lblValue";
			this.o__0O.0o.().Size = new Size(47, 12);
			this.o__0O.0o.().TabIndex = 6;
			this.o__0O.0o.().Text = "取值列:";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(328, 262);
			base.Controls.Add(this.o_o_0.oOoOo_.());
			base.Controls.Add(this.o__0O.0o.());
			base.Controls.Add(this.o__0O.0o.());
			base.Controls.Add(this.o0.O0_oO.());
			base.Controls.Add(this.oO0.ooo.());
			base.Controls.Add(this.OoO_0o_0_.o.());
			base.Controls.Add(this.O__o.0Ooooo.());
			base.Controls.Add(this.o0.O0_oO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o...o...o";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "编辑节点";
			((ISupportInitialize)this.OoO_0o_0_.o.()).EndInit();
			((ISupportInitialize)this.oO0.ooo.()).EndInit();
			((ISupportInitialize)this.o0.O0_oO.()).EndInit();
			((ISupportInitialize)this.o__0O.0o.()).EndInit();
			((ISupportInitialize)this.o_o_0.oOoOo_.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x000201F5 File Offset: 0x0001E3F5
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0O_o0.o_OO.;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x000201FD File Offset: 0x0001E3FD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0O_o0.o_OO. = A_0;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00020206 File Offset: 0x0001E406
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OoO0O.0__0O.;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0002020E File Offset: 0x0001E40E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OoO0O.0__0O. = A_0;
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00020217 File Offset: 0x0001E417
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0O_o0.o_OO.;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00020220 File Offset: 0x0001E420
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			EventHandler value = new EventHandler(this.oo._oOO_0.);
			C1TextBox o0O_o0.o_OO. = this.O0O_o0.o_OO.;
			if (o0O_o0.o_OO. != null)
			{
				o0O_o0.o_OO..Leave -= value;
			}
			this.O0O_o0.o_OO. = A_0;
			o0O_o0.o_OO. = this.O0O_o0.o_OO.;
			if (o0O_o0.o_OO. != null)
			{
				o0O_o0.o_OO..Leave += value;
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00020263 File Offset: 0x0001E463
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_O.0oo.;
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0002026B File Offset: 0x0001E46B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_O.0oo. = A_0;
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00020274 File Offset: 0x0001E474
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo._oOO_0.;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0002027C File Offset: 0x0001E47C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_._o__OO_0_o0.);
			C1Button c1Button = this.oo._oOO_0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo._oOO_0. = A_0;
			c1Button = this.oo._oOO_0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x000202BF File Offset: 0x0001E4BF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OoO0O.0__0O.;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x000202C7 File Offset: 0x0001E4C7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OoO0O.0__0O. = A_0;
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x000202D0 File Offset: 0x0001E4D0
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.Oo_O_OoOO.0.;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x000202D8 File Offset: 0x0001E4D8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.Oo_O_OoOO.0. = A_0;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x000202E1 File Offset: 0x0001E4E1
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo_O_OoOO.0.;
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x000202E9 File Offset: 0x0001E4E9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo_O_OoOO.0. = A_0;
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x000202F2 File Offset: 0x0001E4F2
		[CompilerGenerated]
		public TreeNode <<EMPTY_NAME>>()
		{
			return this.O0O_o0.o_OO.;
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x000202FA File Offset: 0x0001E4FA
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(TreeNode A_0)
		{
			this.O0O_o0.o_OO. = A_0;
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00020303 File Offset: 0x0001E503
		[CompilerGenerated]
		public TreeNode <<EMPTY_NAME>>()
		{
			return this.OoO0O.0__0O.;
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0002030B File Offset: 0x0001E50B
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(TreeNode A_0)
		{
			this.OoO0O.0__0O. = A_0;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00020314 File Offset: 0x0001E514
		[CompilerGenerated]
		public o__OO__O0_ooO <<EMPTY_NAME>>()
		{
			return this.O0O_o0.o_OO.;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0002031C File Offset: 0x0001E51C
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(o__OO__O0_ooO A_0)
		{
			this.O0O_o0.o_OO. = A_0;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00020325 File Offset: 0x0001E525
		public o\u3002\u3002\u30000\u3000(o__OO__O0_ooO A_0, TreeNode A_1, TreeNode A_2)
		{
			base.Load += this.O__o.0Ooooo.;
			this.O0O_o0.o_OO. = false;
			this.o_o_0.oOoOo_.();
			this.oo._oOO_0.(A_0);
			this.oo._oOO_0.(A_1);
			this.OoO_0o_0_.o.(A_2);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00020361 File Offset: 0x0001E561
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00020378 File Offset: 0x0001E578
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = this.OoO_0o_0_.o.().Text.Trim();
			string text2 = this.oO0.ooo.().Text.Trim();
			if (Operators.CompareString(text, "", true) != 0 && Operators.CompareString(text2, "", true) != 0)
			{
				string text3 = "";
				if (this.o__0O.0o.() != null)
				{
					text3 = this.o__0O.0o.().Name;
				}
				if (this.o0.O0_oO.().oO_O.0ooO000. == oo0.o0O0O_._000Oo0.)
				{
					if (Operators.CompareString(text3, text, true) != 0)
					{
						if (this.o0.O0_oO.().O__oOO_0oO.O..Contains(this.o__0O.0o.()))
						{
							this.o0.O0_oO.().oO_O.0ooO000. = oo0.oo.0oo0__.;
							if (this.o__0O.0o.().Nodes.Count > 0)
							{
								this.O0O_o0.o_OO. = true;
							}
						}
						else if (this.o__0O.0o.().Nodes.Count > 0)
						{
							if (this.o0.O0_oO.().OOoOO00._0__oO.().FindRows(text3).Length > 1)
							{
								this.o0.O0_oO.().oO_O.0ooO000. = oo0.O0.00_0.;
							}
							else if (this.o0.O0_oO.().Nodes.ContainsKey(this.o__0O.0o.().Name) && this.o__0O.0o.().Level > 0)
							{
								this.o0.O0_oO.().oO_O.0ooO000. = oo0.O0.00_0.;
							}
						}
					}
					else if (Operators.CompareString(text3, text, true) == 0 && string.Compare(text3, text, false) != 0)
					{
						this.o0.O0_oO.().oO_O.0ooO000. = oo0.O0.00_0.;
					}
				}
				if (Operators.CompareString(text3, text, true) != 0)
				{
					string text4 = "";
					if (this.o0.O0_oO.().oO_O.0ooO000. == oo0.O0.00_0.)
					{
						text4 = this.o0.O0_oO.().O0OOO0.Oo_OOO.(text3, text, null);
					}
					else if (this.o0.O0_oO.().oO_O.0ooO000. == oo0.o0O0O_._000Oo0.)
					{
						text4 = this.o0.O0_oO.().O0OOO0.Oo_OOO.(text3, text, this.o__0O.0o.());
					}
					else if (this.o0.O0_oO.() != null)
					{
						text4 = this.o0.O0_oO.().O0OOO0.Oo_OOO.(this.o0.O0_oO.().Name, text, text2);
					}
					if (Operators.CompareString(text4, "", true) > 0)
					{
						MessageBox.Show("节点名无效，会导致循环引用:" + text4, "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						return;
					}
					if (this.o0.O0_oO.() != null && this.o0.O0_oO.().FirstNode != null && this.o0.O0_oO.().o__Oo_.oo0.(this.o0.O0_oO.().FirstNode, text))
					{
						MessageBox.Show("节点名无效，已经存在同名的同级节点!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						return;
					}
					if (this.o0.O0_oO.().oO_O.0ooO000. == oo0.O0.00_0.)
					{
						TreeNode treeNode = this.o0.O0_oO.().O0OOO0.Oo_OOO.(text, text3);
						if (treeNode != null)
						{
							MessageBox.Show("命名冲突，\"" + treeNode.Parent.FullPath + "\"下同时存在新旧名称的节点！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							return;
						}
					}
					if ((this.o0.O0_oO.().oO_O.0ooO000. == oo0.O0.00_0. || this.o0.O0_oO.().oO_O.0ooO000. == oo0.oO_o_OO.0. || (this.o0.O0_oO.().oO_O.0ooO000. == oo0.o0O0O_._000Oo0. && this.o__0O.0o.().Nodes.Count > 0)) && this.o0.O0_oO.().O0ooO___0Oo._.(this.o__0O.0o.(), text))
					{
						MessageBox.Show("节点名无效，已经存在同名节点!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						return;
					}
				}
				if (this.O0O_o0.o_OO.)
				{
					List<TreeNode> list = new List<TreeNode>();
					O__OO0__O.o_o__0._Oo.(this.o__0O.0o.().Nodes, list);
					for (int i = list.Count - 1; i >= 0; i += -1)
					{
						TreeNode treeNode2 = list[i];
						if (this.o0.O0_oO.().O__oOO_0oO.O..Contains(treeNode2))
						{
							this.o0.O0_oO.().O__oOO_0oO.O..Remove(treeNode2);
						}
						int num = this.o0.O0_oO.().O0OOO0.Oo_OOO.().Find(new object[]
						{
							treeNode2.Parent.Name,
							treeNode2.Name
						});
						if (this.o0.O0_oO.().OOoOO00._0__oO.().FindRows(treeNode2.Parent.Name).Length <= 1 && this.o0.O0_oO.().O0OOO0.Oo_OOO.()[num].Row.RowState == DataRowState.Added && num == 0)
						{
							this.o0.O0_oO.().O0OOO0.Oo_OOO.()[num].Row.Delete();
						}
					}
					this.o__0O.0o.().Nodes.Clear();
					if (this.o__0O.0o.().Level > 0)
					{
						try
						{
							foreach (TreeNode treeNode3 in O__OO0__O.o_o__0._Oo.(this.o0.O0_oO.()))
							{
								if (treeNode3.Level > 0 && treeNode3 != this.o__0O.0o.() && Operators.CompareString(treeNode3.Name, this.o__0O.0o.().Name, true) == 0 && Operators.CompareString(treeNode3.Parent.Name, this.o__0O.0o.().Parent.Name, true) == 0)
								{
									treeNode3.Nodes.Clear();
								}
							}
						}
						finally
						{
							List<TreeNode>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
					}
				}
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0002083C File Offset: 0x0001EA3C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.OoO_0o_0_.o.().Text.Trim(), "", true) > 0)
			{
				string key = this.OoO_0o_0_.o.().Text.Trim();
				int num = this.o0.O0_oO.().OOoOO00._0__oO.().Find(key);
				if (num >= 0)
				{
					this.oO0.ooo.().Value = RuntimeHelpers.GetObjectValue(this.o0.O0_oO.().OOoOO00._0__oO.()[num][this.o0.O0_oO.().o._o_0_0_ooOO.]);
				}
			}
		}

		// Token: 0x04000184 RID: 388
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000185 RID: 389
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000186 RID: 390
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000187 RID: 391
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000188 RID: 392
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000189 RID: 393
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400018A RID: 394
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400018B RID: 395
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400018C RID: 396
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400018D RID: 397
		[CompilerGenerated]
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x0400018E RID: 398
		[CompilerGenerated]
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x0400018F RID: 399
		[CompilerGenerated]
		private o__OO__O0_ooO <<EMPTY_NAME>>;

		// Token: 0x04000190 RID: 400
		internal bool <<EMPTY_NAME>>;
	}
}

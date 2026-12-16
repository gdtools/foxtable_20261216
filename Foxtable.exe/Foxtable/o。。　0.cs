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
	// Token: 0x020000AF RID: 175
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class o\u3002\u3002\u30000\u3000 : Form
	{
		// Token: 0x060006DF RID: 1759 RVA: 0x000327C0 File Offset: 0x000309C0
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

		// Token: 0x060006E0 RID: 1760 RVA: 0x00032800 File Offset: 0x00030A00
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

		// Token: 0x060006E1 RID: 1761 RVA: 0x00032CE1 File Offset: 0x00030EE1
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0O_o0.o_OO.;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00032CE9 File Offset: 0x00030EE9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0O_o0.o_OO. = A_0;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00032CF2 File Offset: 0x00030EF2
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OoO0O.0__0O.;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00032CFA File Offset: 0x00030EFA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OoO0O.0__0O. = A_0;
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00032D03 File Offset: 0x00030F03
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0O_o0.o_OO.;
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00032D0C File Offset: 0x00030F0C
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

		// Token: 0x060006E7 RID: 1767 RVA: 0x00032D4F File Offset: 0x00030F4F
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_O.0oo.;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00032D57 File Offset: 0x00030F57
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_O.0oo. = A_0;
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00032D60 File Offset: 0x00030F60
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo._oOO_0.;
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00032D68 File Offset: 0x00030F68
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

		// Token: 0x060006EB RID: 1771 RVA: 0x00032DAB File Offset: 0x00030FAB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OoO0O.0__0O.;
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00032DB3 File Offset: 0x00030FB3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OoO0O.0__0O. = A_0;
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00032DBC File Offset: 0x00030FBC
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.Oo_O_OoOO.0.;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00032DC4 File Offset: 0x00030FC4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.Oo_O_OoOO.0. = A_0;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00032DCD File Offset: 0x00030FCD
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo_O_OoOO.0.;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00032DD5 File Offset: 0x00030FD5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo_O_OoOO.0. = A_0;
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00032DDE File Offset: 0x00030FDE
		[CompilerGenerated]
		public TreeNode <<EMPTY_NAME>>()
		{
			return this.O0O_o0.o_OO.;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00032DE6 File Offset: 0x00030FE6
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(TreeNode A_0)
		{
			this.O0O_o0.o_OO. = A_0;
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00032DEF File Offset: 0x00030FEF
		[CompilerGenerated]
		public TreeNode <<EMPTY_NAME>>()
		{
			return this.OoO0O.0__0O.;
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00032DF7 File Offset: 0x00030FF7
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(TreeNode A_0)
		{
			this.OoO0O.0__0O. = A_0;
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00032E00 File Offset: 0x00031000
		[CompilerGenerated]
		public o__OO__O0_ooO <<EMPTY_NAME>>()
		{
			return this.O0O_o0.o_OO.;
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00032E08 File Offset: 0x00031008
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(o__OO__O0_ooO A_0)
		{
			this.O0O_o0.o_OO. = A_0;
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00032E11 File Offset: 0x00031011
		public o\u3002\u3002\u30000\u3000(o__OO__O0_ooO A_0, TreeNode A_1, TreeNode A_2)
		{
			base.Load += this.O__o.0Ooooo.;
			this.O0O_o0.o_OO. = false;
			this.o_o_0.oOoOo_.();
			this.oo._oOO_0.(A_0);
			this.oo._oOO_0.(A_1);
			this.OoO_0o_0_.o.(A_2);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00032E4D File Offset: 0x0003104D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00032E64 File Offset: 0x00031064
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

		// Token: 0x060006FA RID: 1786 RVA: 0x00033328 File Offset: 0x00031528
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

		// Token: 0x040001EF RID: 495
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040001F0 RID: 496
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040001F1 RID: 497
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040001F2 RID: 498
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040001F3 RID: 499
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040001F4 RID: 500
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040001F5 RID: 501
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040001F6 RID: 502
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040001F7 RID: 503
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040001F8 RID: 504
		[CompilerGenerated]
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x040001F9 RID: 505
		[CompilerGenerated]
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x040001FA RID: 506
		[CompilerGenerated]
		private o__OO__O0_ooO <<EMPTY_NAME>>;

		// Token: 0x040001FB RID: 507
		internal bool <<EMPTY_NAME>>;
	}
}

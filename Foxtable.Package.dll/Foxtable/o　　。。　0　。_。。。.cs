using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000191 RID: 401
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class o\u3000\u3000\u3002\u3002\u30000\u3000\u3002_\u3002\u3002\u3002 : Form
	{
		// Token: 0x06001283 RID: 4739 RVA: 0x00070B40 File Offset: 0x0006ED40
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OO.o_Oo_. != null)
				{
					this.OO.o_Oo_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x00070B80 File Offset: 0x0006ED80
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O.___O.(new C1Button());
			this.O_.oo0o0_.(new C1Button());
			this.O_.oo0o0_.(new Label());
			this.O_.oo0o0_.(new TreeView());
			base.SuspendLayout();
			this.O.___O.().Location = new Point(242, 473);
			this.O.___O.().Name = "btnCancel";
			this.O.___O.().Size = new Size(75, 23);
			this.O.___O.().TabIndex = 8;
			this.O.___O.().Text = "取消";
			this.O.___O.().UseVisualStyleBackColor = true;
			this.O_.oo0o0_.().Location = new Point(161, 473);
			this.O_.oo0o0_.().Name = "btnOK";
			this.O_.oo0o0_.().Size = new Size(75, 23);
			this.O_.oo0o0_.().TabIndex = 7;
			this.O_.oo0o0_.().Text = "确定";
			this.O_.oo0o0_.().UseVisualStyleBackColor = true;
			this.O_.oo0o0_.().AutoSize = true;
			this.O_.oo0o0_.().Location = new Point(14, 12);
			this.O_.oo0o0_.().Name = "Label2";
			this.O_.oo0o0_.().Size = new Size(95, 12);
			this.O_.oo0o0_.().TabIndex = 6;
			this.O_.oo0o0_.().Text = "选择会议参与者:";
			this.O_.oo0o0_.().CheckBoxes = true;
			this.O_.oo0o0_.().Location = new Point(16, 35);
			this.O_.oo0o0_.().Name = "trvUsers";
			this.O_.oo0o0_.().Size = new Size(449, 419);
			this.O_.oo0o0_.().TabIndex = 5;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(479, 508);
			base.Controls.Add(this.O.___O.());
			base.Controls.Add(this.O_.oo0o0_.());
			base.Controls.Add(this.O_.oo0o0_.());
			base.Controls.Add(this.O_.oo0o0_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.....0.";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "选择会议参与者";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x00070DFC File Offset: 0x0006EFFC
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.o_Oo_.;
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00070E04 File Offset: 0x0006F004
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooooO0_.o.);
			C1Button oo.o_Oo_. = this.OO.o_Oo_.;
			if (oo.o_Oo_. != null)
			{
				oo.o_Oo_..Click -= value;
			}
			this.OO.o_Oo_. = A_0;
			oo.o_Oo_. = this.OO.o_Oo_.;
			if (oo.o_Oo_. != null)
			{
				oo.o_Oo_..Click += value;
			}
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x00070E47 File Offset: 0x0006F047
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0oO00O0O0O.o.;
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00070E50 File Offset: 0x0006F050
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0O.00.);
			C1Button oo0oO00O0O0O.o. = this.Oo0oO00O0O0O.o.;
			if (oo0oO00O0O0O.o. != null)
			{
				oo0oO00O0O0O.o..Click -= value;
			}
			this.Oo0oO00O0O0O.o. = A_0;
			oo0oO00O0O0O.o. = this.Oo0oO00O0O0O.o.;
			if (oo0oO00O0O0O.o. != null)
			{
				oo0oO00O0O0O.o..Click += value;
			}
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x00070E93 File Offset: 0x0006F093
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO.o_Oo_.;
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00070E9B File Offset: 0x0006F09B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO.o_Oo_. = A_0;
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x00070EA4 File Offset: 0x0006F0A4
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.OO.o_Oo_.;
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00070EAC File Offset: 0x0006F0AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TreeView A_0)
		{
			TreeViewEventHandler value = new TreeViewEventHandler(this.OO.o_Oo_.);
			TreeView oo.o_Oo_. = this.OO.o_Oo_.;
			if (oo.o_Oo_. != null)
			{
				oo.o_Oo_..AfterCheck -= value;
			}
			this.OO.o_Oo_. = A_0;
			oo.o_Oo_. = this.OO.o_Oo_.;
			if (oo.o_Oo_. != null)
			{
				oo.o_Oo_..AfterCheck += value;
			}
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00070EF0 File Offset: 0x0006F0F0
		public o\u3000\u3000\u3002\u3002\u30000\u3000\u3002_\u3002\u3002\u3002(IMClient A_0, ImageList A_1, List<IMBuddy> A_2)
		{
			base.FormClosed += this.O_.oo0o0_.;
			this.O_.oo0o0_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.OO.o_Oo_. = A_0;
			TreeView treeView = this.O_.oo0o0_.();
			treeView.ImageList = A_1;
			try
			{
				foreach (IMBuddy imbuddy in this.OO.o_Oo_..Buddies)
				{
					if (!imbuddy.FromWeChat)
					{
						string text = imbuddy.UserGroup;
						string text2 = imbuddy.SimpleName;
						if (!treeView.Nodes.ContainsKey(text))
						{
							TreeNode treeNode = treeView.Nodes.Add(text, text);
							treeNode.ImageKey = "group";
							treeNode.SelectedImageKey = "group";
						}
						TreeNode treeNode2 = treeView.Nodes[text].Nodes.Add(text2, text2);
						treeNode2.Tag = imbuddy;
						if (imbuddy.OnLine)
						{
							treeNode2.ImageKey = "online2";
							treeNode2.SelectedImageKey = "online2";
						}
						else
						{
							treeNode2.ImageKey = "offline2";
							treeNode2.SelectedImageKey = "offline2";
						}
						if (A_2.Contains(imbuddy))
						{
							treeNode2.Checked = true;
						}
					}
				}
			}
			finally
			{
				IEnumerator<IMBuddy> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			try
			{
				foreach (object obj in this.O_.oo0o0_.().Nodes)
				{
					TreeNode treeNode3 = (TreeNode)obj;
					int num = 0;
					try
					{
						IEnumerator enumerator3 = treeNode3.Nodes.GetEnumerator();
						while (enumerator3.MoveNext())
						{
							if (((TreeNode)enumerator3.Current).Checked)
							{
								num++;
							}
						}
					}
					finally
					{
						IEnumerator enumerator3;
						if (enumerator3 is IDisposable)
						{
							(enumerator3 as IDisposable).Dispose();
						}
					}
					if (num == treeNode3.Nodes.Count)
					{
						treeNode3.Checked = true;
					}
				}
			}
			finally
			{
				IEnumerator enumerator2;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00071108 File Offset: 0x0006F308
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00071114 File Offset: 0x0006F314
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			List<IMBuddy> list = new List<IMBuddy>();
			try
			{
				foreach (object obj in this.O_.oo0o0_.().Nodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					try
					{
						foreach (object obj2 in treeNode.Nodes)
						{
							TreeNode treeNode2 = (TreeNode)obj2;
							if (treeNode2.Checked)
							{
								list.Add((IMBuddy)treeNode2.Tag);
							}
						}
					}
					finally
					{
						IEnumerator enumerator2;
						if (enumerator2 is IDisposable)
						{
							(enumerator2 as IDisposable).Dispose();
						}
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
			if (list.Count < 2)
			{
				MessageBox.Show("请至少选择两个以上的好友参与会议!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (list.Count > 50)
			{
				MessageBox.Show("参与会议的好友不能超过50!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			this.OO.o_Oo_. = list;
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00071220 File Offset: 0x0006F420
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			if (A_1.Node.Level == 0 && (A_1.Action == TreeViewAction.ByMouse || A_1.Action == TreeViewAction.ByKeyboard))
			{
				try
				{
					foreach (object obj in A_1.Node.Nodes)
					{
						((TreeNode)obj).Checked = A_1.Node.Checked;
					}
					return;
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			if (A_1.Node.Level == 1 && !A_1.Node.Checked)
			{
				A_1.Node.Parent.Checked = false;
			}
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x000712D8 File Offset: 0x0006F4D8
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000756 RID: 1878
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000757 RID: 1879
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000758 RID: 1880
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000759 RID: 1881
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400075A RID: 1882
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x0400075B RID: 1883
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x0400075C RID: 1884
		internal List<IMBuddy> <<EMPTY_NAME>>;
	}
}

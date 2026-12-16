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
	// Token: 0x0200019E RID: 414
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class o\u3000\u3000\u3002\u3002\u30000\u3000\u3002_\u3002\u3002\u3002 : Form
	{
		// Token: 0x06001389 RID: 5001 RVA: 0x00085F74 File Offset: 0x00084174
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

		// Token: 0x0600138A RID: 5002 RVA: 0x00085FB4 File Offset: 0x000841B4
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

		// Token: 0x0600138B RID: 5003 RVA: 0x00086230 File Offset: 0x00084430
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.o_Oo_.;
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x00086238 File Offset: 0x00084438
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

		// Token: 0x0600138D RID: 5005 RVA: 0x0008627B File Offset: 0x0008447B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0oO00O0O0O.o.;
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x00086284 File Offset: 0x00084484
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

		// Token: 0x0600138F RID: 5007 RVA: 0x000862C7 File Offset: 0x000844C7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO.o_Oo_.;
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x000862CF File Offset: 0x000844CF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO.o_Oo_. = A_0;
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x000862D8 File Offset: 0x000844D8
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.OO.o_Oo_.;
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x000862E0 File Offset: 0x000844E0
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

		// Token: 0x06001393 RID: 5011 RVA: 0x00086324 File Offset: 0x00084524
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

		// Token: 0x06001394 RID: 5012 RVA: 0x0008653C File Offset: 0x0008473C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x00086548 File Offset: 0x00084748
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

		// Token: 0x06001396 RID: 5014 RVA: 0x00086654 File Offset: 0x00084854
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

		// Token: 0x06001397 RID: 5015 RVA: 0x0008670C File Offset: 0x0008490C
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040007CA RID: 1994
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040007CB RID: 1995
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007CC RID: 1996
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007CD RID: 1997
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040007CE RID: 1998
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x040007CF RID: 1999
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x040007D0 RID: 2000
		internal List<IMBuddy> <<EMPTY_NAME>>;
	}
}

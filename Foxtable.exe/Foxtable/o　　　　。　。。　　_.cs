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
	// Token: 0x0200019D RID: 413
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3000\u3000_\u3000 : Form
	{
		// Token: 0x06001372 RID: 4978 RVA: 0x0008563C File Offset: 0x0008383C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0O___o_.o. != null)
				{
					this.o0O___o_.o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x0008567C File Offset: 0x0008387C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oOo0_0oo__o.0.(new TreeView());
			this.o_._o_.(new Label());
			this.o.0O0O0O.(new C1TextBox());
			this.oOo0_0oo__o.0.(new Label());
			this.oOo0_0oo__o.0.(new C1Button());
			this.o.0O0O0O.(new C1Button());
			this.oOo0_0oo__o.0.(new C1TextBox());
			this.o.0O0O0O.(new Label());
			base.SuspendLayout();
			this.oO_0.O0.().CheckBoxes = true;
			this.oO_0.O0.().Location = new Point(14, 138);
			this.oO_0.O0.().Name = "trvUsers";
			this.oO_0.O0.().Size = new Size(449, 388);
			this.oO_0.O0.().TabIndex = 2;
			this.oO_0.O0.().AutoSize = true;
			this.oO_0.O0.().Location = new Point(14, 15);
			this.oO_0.O0.().Name = "Label1";
			this.oO_0.O0.().Size = new Size(59, 12);
			this.oO_0.O0.().TabIndex = 1;
			this.oO_0.O0.().Text = "会议名称:";
			this.oOo0_0oo__o.0.().Location = new Point(14, 36);
			this.oOo0_0oo__o.0.().Name = "txtMeetingName";
			this.oOo0_0oo__o.0.().Size = new Size(449, 21);
			this.oOo0_0oo__o.0.().TabIndex = 0;
			this.OOO0._o.().AutoSize = true;
			this.OOO0._o.().Location = new Point(14, 117);
			this.OOO0._o.().Name = "Label2";
			this.OOO0._o.().Size = new Size(95, 12);
			this.OOO0._o.().TabIndex = 3;
			this.OOO0._o.().Text = "选择会议参与者:";
			this.oO_0.O0.().Location = new Point(159, 540);
			this.oO_0.O0.().Name = "btnOK";
			this.oO_0.O0.().Size = new Size(75, 23);
			this.oO_0.O0.().TabIndex = 3;
			this.oO_0.O0.().Text = "确定";
			this.oO_0.O0.().UseVisualStyleBackColor = true;
			this.OOO0._o.().Location = new Point(240, 540);
			this.OOO0._o.().Name = "btnCancel";
			this.OOO0._o.().Size = new Size(75, 23);
			this.OOO0._o.().TabIndex = 4;
			this.OOO0._o.().Text = "取消";
			this.OOO0._o.().UseVisualStyleBackColor = true;
			this.OOO0._o.().Location = new Point(14, 87);
			this.OOO0._o.().Name = "txtDescription";
			this.OOO0._o.().Size = new Size(449, 21);
			this.OOO0._o.().TabIndex = 1;
			this.O00_0._o000.().AutoSize = true;
			this.O00_0._o000.().Location = new Point(14, 66);
			this.O00_0._o000.().Name = "Label3";
			this.O00_0._o000.().Size = new Size(59, 12);
			this.O00_0._o000.().TabIndex = 5;
			this.O00_0._o000.().Text = "会议主题:";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(475, 575);
			base.Controls.Add(this.OOO0._o.());
			base.Controls.Add(this.O00_0._o000.());
			base.Controls.Add(this.OOO0._o.());
			base.Controls.Add(this.oO_0.O0.());
			base.Controls.Add(this.OOO0._o.());
			base.Controls.Add(this.oOo0_0oo__o.0.());
			base.Controls.Add(this.oO_0.O0.());
			base.Controls.Add(this.oO_0.O0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "Oo00..o.";
			base.ShowIcon = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "新建会议";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x00085AB9 File Offset: 0x00083CB9
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.o_0OOOo.O0000_.;
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x00085AC4 File Offset: 0x00083CC4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TreeView A_0)
		{
			TreeViewEventHandler value = new TreeViewEventHandler(this.o_0OOOo.O0000_.);
			TreeView treeView = this.o_0OOOo.O0000_.;
			if (treeView != null)
			{
				treeView.AfterCheck -= value;
			}
			this.o_0OOOo.O0000_. = A_0;
			treeView = this.o_0OOOo.O0000_.;
			if (treeView != null)
			{
				treeView.AfterCheck += value;
			}
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x00085B07 File Offset: 0x00083D07
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_0OOOo.O0000_.;
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x00085B0F File Offset: 0x00083D0F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_0OOOo.O0000_. = A_0;
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x00085B18 File Offset: 0x00083D18
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_0OOOo.O0000_.;
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x00085B20 File Offset: 0x00083D20
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_0OOOo.O0000_. = A_0;
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x00085B29 File Offset: 0x00083D29
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0o_0.O_0Oo.;
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x00085B31 File Offset: 0x00083D31
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0o_0.O_0Oo. = A_0;
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x00085B3A File Offset: 0x00083D3A
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0OOOo.O0000_.;
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x00085B44 File Offset: 0x00083D44
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOO0._o.);
			C1Button c1Button = this.o_0OOOo.O0000_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_0OOOo.O0000_. = A_0;
			c1Button = this.o_0OOOo.O0000_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x00085B87 File Offset: 0x00083D87
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o_0.O_0Oo.;
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x00085B90 File Offset: 0x00083D90
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO.O0OooO0O.);
			C1Button o0o_0.O_0Oo. = this.O0o_0.O_0Oo.;
			if (o0o_0.O_0Oo. != null)
			{
				o0o_0.O_0Oo..Click -= value;
			}
			this.O0o_0.O_0Oo. = A_0;
			o0o_0.O_0Oo. = this.O0o_0.O_0Oo.;
			if (o0o_0.O_0Oo. != null)
			{
				o0o_0.O_0Oo..Click += value;
			}
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x00085BD3 File Offset: 0x00083DD3
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0o_0.O_0Oo.;
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x00085BDB File Offset: 0x00083DDB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O0o_0.O_0Oo. = A_0;
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x00085BE4 File Offset: 0x00083DE4
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO.Oo_.;
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x00085BEC File Offset: 0x00083DEC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO.Oo_. = A_0;
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x00085BF8 File Offset: 0x00083DF8
		internal o\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3000\u3000_\u3000(IMClient A_0, ImageList A_1)
		{
			base.Closed += this.oO_0.O0.;
			this.oOo0_0oo__o.0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o0O___o_.o. = A_0;
			TreeView treeView = this.oO_0.O0.();
			treeView.ImageList = A_1;
			try
			{
				foreach (IMBuddy imbuddy in this.o0O___o_.o..Buddies)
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
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00085D40 File Offset: 0x00083F40
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x00085D4C File Offset: 0x00083F4C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.oOo0_0oo__o.0.().Text.Trim(), "", true) == 0 || Operators.CompareString(this.OOO0._o.().Text.Trim(), "", true) == 0)
			{
				MessageBox.Show("请输入会议名称和描述！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			List<IMBuddy> list = new List<IMBuddy>();
			try
			{
				foreach (object obj in this.oO_0.O0.().Nodes)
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
			this.o_0OOOo.O0000_. = list;
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x00085EA4 File Offset: 0x000840A4
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			if (A_1.Action == TreeViewAction.ByKeyboard || A_1.Action == TreeViewAction.ByMouse)
			{
				if (A_1.Node.Level == 0)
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
				if (!A_1.Node.Checked && A_1.Node.Parent.Checked)
				{
					A_1.Node.Parent.Checked = false;
				}
			}
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x00085F60 File Offset: 0x00084160
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040007BF RID: 1983
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040007C0 RID: 1984
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x040007C1 RID: 1985
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040007C2 RID: 1986
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040007C3 RID: 1987
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040007C4 RID: 1988
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007C5 RID: 1989
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007C6 RID: 1990
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040007C7 RID: 1991
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040007C8 RID: 1992
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x040007C9 RID: 1993
		internal List<IMBuddy> <<EMPTY_NAME>>;
	}
}

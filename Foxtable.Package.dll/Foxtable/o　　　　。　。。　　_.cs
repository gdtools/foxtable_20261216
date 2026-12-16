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
	// Token: 0x02000190 RID: 400
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3000\u3000_\u3000 : Form
	{
		// Token: 0x0600126C RID: 4716 RVA: 0x00070208 File Offset: 0x0006E408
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

		// Token: 0x0600126D RID: 4717 RVA: 0x00070248 File Offset: 0x0006E448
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

		// Token: 0x0600126E RID: 4718 RVA: 0x00070685 File Offset: 0x0006E885
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.o_0OOOo.O0000_.;
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x00070690 File Offset: 0x0006E890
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

		// Token: 0x06001270 RID: 4720 RVA: 0x000706D3 File Offset: 0x0006E8D3
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_0OOOo.O0000_.;
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x000706DB File Offset: 0x0006E8DB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_0OOOo.O0000_. = A_0;
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x000706E4 File Offset: 0x0006E8E4
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_0OOOo.O0000_.;
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x000706EC File Offset: 0x0006E8EC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_0OOOo.O0000_. = A_0;
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x000706F5 File Offset: 0x0006E8F5
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0o_0.O_0Oo.;
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x000706FD File Offset: 0x0006E8FD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0o_0.O_0Oo. = A_0;
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x00070706 File Offset: 0x0006E906
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0OOOo.O0000_.;
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x00070710 File Offset: 0x0006E910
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

		// Token: 0x06001278 RID: 4728 RVA: 0x00070753 File Offset: 0x0006E953
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o_0.O_0Oo.;
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x0007075C File Offset: 0x0006E95C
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

		// Token: 0x0600127A RID: 4730 RVA: 0x0007079F File Offset: 0x0006E99F
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O0o_0.O_0Oo.;
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x000707A7 File Offset: 0x0006E9A7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O0o_0.O_0Oo. = A_0;
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x000707B0 File Offset: 0x0006E9B0
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO.Oo_.;
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x000707B8 File Offset: 0x0006E9B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO.Oo_. = A_0;
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x000707C4 File Offset: 0x0006E9C4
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

		// Token: 0x0600127F RID: 4735 RVA: 0x0007090C File Offset: 0x0006EB0C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x00070918 File Offset: 0x0006EB18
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

		// Token: 0x06001281 RID: 4737 RVA: 0x00070A70 File Offset: 0x0006EC70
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

		// Token: 0x06001282 RID: 4738 RVA: 0x00070B2C File Offset: 0x0006ED2C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400074B RID: 1867
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400074C RID: 1868
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x0400074D RID: 1869
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400074E RID: 1870
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400074F RID: 1871
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000750 RID: 1872
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000751 RID: 1873
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000752 RID: 1874
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000753 RID: 1875
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000754 RID: 1876
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x04000755 RID: 1877
		internal List<IMBuddy> <<EMPTY_NAME>>;
	}
}

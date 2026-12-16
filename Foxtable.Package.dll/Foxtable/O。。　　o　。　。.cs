using System;
using System.Collections;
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
	// Token: 0x020003F5 RID: 1013
	[DesignerGenerated]
	internal partial class O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000 : Form
	{
		// Token: 0x060040B0 RID: 16560 RVA: 0x001BF29C File Offset: 0x001BD49C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0__o_0o._OOO0. != null)
				{
					this.o0__o_0o._OOO0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060040B1 RID: 16561 RVA: 0x001BF2DC File Offset: 0x001BD4DC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oo.OO__00oO0o0.(new C1Button());
			this.o0o.0O.(new C1Button());
			this.O_o00O._.(new C1Button());
			this.OO0_0o_O.___.(new C1Button());
			this.Oo_0o__.0_0.(new C1Button());
			this.o0oO0__O._O__.(new TreeView());
			this.o0oO0__O._O__.(new PropertyGrid());
			this.Ooo0O._oo0.(new C1Button());
			this.o_Ooo0._.(new C1Button());
			base.SuspendLayout();
			this.O0._O_Oo0__0.().Location = new Point(163, 12);
			this.O0._O_Oo0__0.().Name = "btnAddGroup";
			this.O0._O_Oo0__0.().Size = new Size(75, 23);
			this.O0._O_Oo0__0.().TabIndex = 1;
			this.O0._O_Oo0__0.().Text = "增加页面";
			this.O0._O_Oo0__0.().UseVisualStyleBackColor = true;
			this.O.oOO_0O00O_Oo.().Location = new Point(163, 41);
			this.O.oOO_0O00O_Oo.().Name = "btnAddTask";
			this.O.oOO_0O00O_Oo.().Size = new Size(75, 23);
			this.O.oOO_0O00O_Oo.().TabIndex = 3;
			this.O.oOO_0O00O_Oo.().Text = "增加任务";
			this.O.oOO_0O00O_Oo.().UseVisualStyleBackColor = true;
			this.o0oo0oo0oOO._o.().Location = new Point(163, 128);
			this.o0oo0oo0oOO._o.().Name = "btnDelete";
			this.o0oo0oo0oOO._o.().Size = new Size(75, 23);
			this.o0oo0oo0oOO._o.().TabIndex = 4;
			this.o0oo0oo0oOO._o.().Text = "删除";
			this.o0oo0oo0oOO._o.().UseVisualStyleBackColor = true;
			this.Oo___0o0.o.().Location = new Point(163, 70);
			this.Oo___0o0.o.().Name = "BtnMoveUp";
			this.Oo___0o0.o.().Size = new Size(75, 23);
			this.Oo___0o0.o.().TabIndex = 5;
			this.Oo___0o0.o.().Text = "上移";
			this.Oo___0o0.o.().UseVisualStyleBackColor = true;
			this.oOO.0O0O.().Location = new Point(163, 99);
			this.oOO.0O0O.().Name = "btnNoveDown";
			this.oOO.0O0O.().Size = new Size(75, 23);
			this.oOO.0O0O.().TabIndex = 6;
			this.oOO.0O0O.().Text = "下移";
			this.oOO.0O0O.().UseVisualStyleBackColor = true;
			this.o0oo0oo0oOO._o.().HideSelection = false;
			this.o0oo0oo0oOO._o.().Location = new Point(12, 12);
			this.o0oo0oo0oOO._o.().Name = "TreeView1";
			this.o0oo0oo0oOO._o.().Size = new Size(145, 275);
			this.o0oo0oo0oOO._o.().TabIndex = 7;
			this.o0oo0oo0oOO._o.().Location = new Point(244, 12);
			this.o0oo0oo0oOO._o.().Name = "PropertyGrid1";
			this.o0oo0oo0oOO._o.().Size = new Size(275, 275);
			this.o0oo0oo0oOO._o.().TabIndex = 8;
			this.o0oo0oo0oOO._o.().ToolbarVisible = false;
			this.o.__0.().Location = new Point(364, 302);
			this.o.__0.().Name = "btnOk";
			this.o.__0.().Size = new Size(75, 23);
			this.o.__0.().TabIndex = 9;
			this.o.__0.().Text = "确定";
			this.o.__0.().UseVisualStyleBackColor = true;
			this.oO_.0oo.().Location = new Point(445, 302);
			this.oO_.0oo.().Name = "btnCancel";
			this.oO_.0oo.().Size = new Size(75, 23);
			this.oO_.0oo.().TabIndex = 10;
			this.oO_.0oo.().Text = "取消";
			this.oO_.0oo.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(531, 336);
			base.Controls.Add(this.oO_.0oo.());
			base.Controls.Add(this.o.__0.());
			base.Controls.Add(this.o0oo0oo0oOO._o.());
			base.Controls.Add(this.o0oo0oo0oOO._o.());
			base.Controls.Add(this.oOO.0O0O.());
			base.Controls.Add(this.Oo___0o0.o.());
			base.Controls.Add(this.o0oo0oo0oOO._o.());
			base.Controls.Add(this.O.oOO_0O00O_Oo.());
			base.Controls.Add(this.O0._O_Oo0__0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.00.O0o";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "任务栏编辑器";
			base.ResumeLayout(false);
		}

		// Token: 0x060040B2 RID: 16562 RVA: 0x001BF7CB File Offset: 0x001BD9CB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0oO0__O._O__.;
		}

		// Token: 0x060040B3 RID: 16563 RVA: 0x001BF7D4 File Offset: 0x001BD9D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0O._00_o.);
			C1Button c1Button = this.o0oO0__O._O__.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0oO0__O._O__. = A_0;
			c1Button = this.o0oO0__O._O__.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060040B4 RID: 16564 RVA: 0x001BF817 File Offset: 0x001BDA17
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O._Ooo__00_O.;
		}

		// Token: 0x060040B5 RID: 16565 RVA: 0x001BF820 File Offset: 0x001BDA20
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_o0o.00.);
			C1Button o._Ooo__00_O. = this.O._Ooo__00_O.;
			if (o._Ooo__00_O. != null)
			{
				o._Ooo__00_O..Click -= value;
			}
			this.O._Ooo__00_O. = A_0;
			o._Ooo__00_O. = this.O._Ooo__00_O.;
			if (o._Ooo__00_O. != null)
			{
				o._Ooo__00_O..Click += value;
			}
		}

		// Token: 0x060040B6 RID: 16566 RVA: 0x001BF863 File Offset: 0x001BDA63
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.o0_000_.;
		}

		// Token: 0x060040B7 RID: 16567 RVA: 0x001BF86C File Offset: 0x001BDA6C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_0O0o.OOO.);
			C1Button c1Button = this.o.o0_000_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.o0_000_. = A_0;
			c1Button = this.o.o0_000_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060040B8 RID: 16568 RVA: 0x001BF8AF File Offset: 0x001BDAAF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_0o0oo__Oo.O.;
		}

		// Token: 0x060040B9 RID: 16569 RVA: 0x001BF8B8 File Offset: 0x001BDAB8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_o_0oo0_.0O0_.);
			C1Button oo_0o0oo__Oo.O. = this.OO_0o0oo__Oo.O.;
			if (oo_0o0oo__Oo.O. != null)
			{
				oo_0o0oo__Oo.O..Click -= value;
			}
			this.OO_0o0oo__Oo.O. = A_0;
			oo_0o0oo__Oo.O. = this.OO_0o0oo__Oo.O.;
			if (oo_0o0oo__Oo.O. != null)
			{
				oo_0o0oo__Oo.O..Click += value;
			}
		}

		// Token: 0x060040BA RID: 16570 RVA: 0x001BF8FB File Offset: 0x001BDAFB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0_0._0_Oo0.;
		}

		// Token: 0x060040BB RID: 16571 RVA: 0x001BF904 File Offset: 0x001BDB04
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0.oO.);
			C1Button c1Button = this.o0_0._0_Oo0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0_0._0_Oo0. = A_0;
			c1Button = this.o0_0._0_Oo0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060040BC RID: 16572 RVA: 0x001BF947 File Offset: 0x001BDB47
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.o0__o_0o._OOO0.;
		}

		// Token: 0x060040BD RID: 16573 RVA: 0x001BF950 File Offset: 0x001BDB50
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TreeView A_0)
		{
			TreeViewEventHandler value = new TreeViewEventHandler(this.o0oO0__O._O__.);
			TreeView treeView = this.o0__o_0o._OOO0.;
			if (treeView != null)
			{
				treeView.AfterSelect -= value;
			}
			this.o0__o_0o._OOO0. = A_0;
			treeView = this.o0__o_0o._OOO0.;
			if (treeView != null)
			{
				treeView.AfterSelect += value;
			}
		}

		// Token: 0x060040BE RID: 16574 RVA: 0x001BF993 File Offset: 0x001BDB93
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.o0__o_0o._OOO0.;
		}

		// Token: 0x060040BF RID: 16575 RVA: 0x001BF99C File Offset: 0x001BDB9C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyTabChangedEventHandler value = new PropertyTabChangedEventHandler(this.o0o.0O.);
			PropertyValueChangedEventHandler value2 = new PropertyValueChangedEventHandler(this.o0o.0O.);
			PropertyGrid propertyGrid = this.o0__o_0o._OOO0.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyTabChanged -= value;
				propertyGrid.PropertyValueChanged -= value2;
			}
			this.o0__o_0o._OOO0. = A_0;
			propertyGrid = this.o0__o_0o._OOO0.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyTabChanged += value;
				propertyGrid.PropertyValueChanged += value2;
			}
		}

		// Token: 0x060040C0 RID: 16576 RVA: 0x001BF9FA File Offset: 0x001BDBFA
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_.0OooO.;
		}

		// Token: 0x060040C1 RID: 16577 RVA: 0x001BFA04 File Offset: 0x001BDC04
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOo_0o0._o0Oo.);
			C1Button c1Button = this.o_.0OooO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_.0OooO. = A_0;
			c1Button = this.o_.0OooO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060040C2 RID: 16578 RVA: 0x001BFA47 File Offset: 0x001BDC47
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO0000_.o_o0o0.;
		}

		// Token: 0x060040C3 RID: 16579 RVA: 0x001BFA50 File Offset: 0x001BDC50
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.o00_o00_0oOO.);
			C1Button oo0000_.o_o0o0. = this.OO0000_.o_o0o0.;
			if (oo0000_.o_o0o0. != null)
			{
				oo0000_.o_o0o0..Click -= value;
			}
			this.OO0000_.o_o0o0. = A_0;
			oo0000_.o_o0o0. = this.OO0000_.o_o0o0.;
			if (oo0000_.o_o0o0. != null)
			{
				oo0000_.o_o0o0..Click += value;
			}
		}

		// Token: 0x060040C4 RID: 16580 RVA: 0x001BFA93 File Offset: 0x001BDC93
		public O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000()
		{
			base.FormClosed += this.OOo_0o0._o0Oo.;
			this.o0o.0O.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060040C5 RID: 16581 RVA: 0x001BFAC8 File Offset: 0x001BDCC8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			TreeView treeView = this.o0oo0oo0oOO._o.();
			TreeNode treeNode = new TreeNode();
			treeView.Nodes.Add(treeNode);
			treeNode.Text = "页面" + Conversions.ToString(treeView.Nodes.Count);
			treeNode.Name = treeNode.Text;
			treeNode.EnsureVisible();
			treeNode.Tag = new TopicPageProperty
			{
				Name = treeNode.Name,
				Text = treeNode.Text
			};
			treeView.SelectedNode = treeNode;
		}

		// Token: 0x060040C6 RID: 16582 RVA: 0x001BFB50 File Offset: 0x001BDD50
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			TreeView treeView = this.o0oo0oo0oOO._o.();
			if (treeView.SelectedNode != null)
			{
				TreeNode treeNode = new TreeNode();
				if (treeView.SelectedNode.Level == 0)
				{
					treeView.SelectedNode.Nodes.Add(treeNode);
					treeNode.Text = "任务" + Conversions.ToString(treeView.SelectedNode.GetNodeCount(false));
				}
				else
				{
					treeView.SelectedNode.Parent.Nodes.Add(treeNode);
					treeNode.Text = "任务" + Conversions.ToString(treeView.SelectedNode.Parent.GetNodeCount(false));
				}
				treeNode.Name = treeNode.Text;
				treeNode.EnsureVisible();
				treeNode.Tag = new TopicLinkProperty
				{
					Name = treeNode.Name,
					Text = treeNode.Text
				};
				treeView.SelectedNode = treeNode;
			}
		}

		// Token: 0x060040C7 RID: 16583 RVA: 0x001BFC34 File Offset: 0x001BDE34
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			TreeView treeView = this.o0oo0oo0oOO._o.();
			if (treeView.SelectedNode != null)
			{
				TreeNode selectedNode = treeView.SelectedNode;
				int index = selectedNode.Index;
				if (index != 0)
				{
					TreeNodeCollection nodes;
					if (selectedNode.Parent == null)
					{
						nodes = treeView.Nodes;
					}
					else
					{
						nodes = selectedNode.Parent.Nodes;
					}
					nodes.Remove(selectedNode);
					nodes.Insert(index - 1, selectedNode);
					treeView.SelectedNode = selectedNode;
					selectedNode.EnsureVisible();
				}
			}
		}

		// Token: 0x060040C8 RID: 16584 RVA: 0x001BFCA0 File Offset: 0x001BDEA0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			TreeView treeView = this.o0oo0oo0oOO._o.();
			if (treeView.SelectedNode != null)
			{
				TreeNode selectedNode = treeView.SelectedNode;
				int index = selectedNode.Index;
				TreeNodeCollection nodes;
				if (selectedNode.Parent == null)
				{
					nodes = treeView.Nodes;
				}
				else
				{
					nodes = selectedNode.Parent.Nodes;
				}
				if (index != nodes.Count - 1)
				{
					nodes.Remove(selectedNode);
					nodes.Insert(index + 1, selectedNode);
					treeView.SelectedNode = selectedNode;
					selectedNode.EnsureVisible();
				}
			}
		}

		// Token: 0x060040C9 RID: 16585 RVA: 0x001BFD14 File Offset: 0x001BDF14
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			TreeView treeView = this.o0oo0oo0oOO._o.();
			if (treeView.SelectedNode != null)
			{
				if (treeView.SelectedNode.Parent == null)
				{
					treeView.Nodes.Remove(treeView.SelectedNode);
				}
				else
				{
					treeView.SelectedNode.Parent.Nodes.Remove(treeView.SelectedNode);
				}
			}
		}

		// Token: 0x060040CA RID: 16586 RVA: 0x001BFD6D File Offset: 0x001BDF6D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x060040CB RID: 16587 RVA: 0x001BFD76 File Offset: 0x001BDF76
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x060040CC RID: 16588 RVA: 0x001BFD80 File Offset: 0x001BDF80
		internal string <<EMPTY_NAME>>()
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				foreach (object obj in this.o0oo0oo0oOO._o.().Nodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append('\f');
					}
					stringBuilder.Append("Page");
					stringBuilder.Append('\f');
					stringBuilder.Append(O__OO0__O.O.__.(RuntimeHelpers.GetObjectValue(treeNode.Tag), false, '\t', false).Replace("\f", ""));
					if (treeNode.Nodes.Count > 0)
					{
						try
						{
							foreach (object obj2 in treeNode.Nodes)
							{
								TreeNode treeNode2 = (TreeNode)obj2;
								stringBuilder.Append('\f');
								stringBuilder.Append(O__OO0__O.O.__.(RuntimeHelpers.GetObjectValue(treeNode2.Tag), false, '\t', false).Replace("\f", ""));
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
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060040CD RID: 16589 RVA: 0x001BFEC4 File Offset: 0x001BE0C4
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o0oo0oo0oOO._o.().Nodes.Clear();
			if (Operators.CompareString(A_0, "", true) != 0)
			{
				foreach (string text in A_0.Split(new char[]
				{
					'\f'
				}))
				{
					if (Operators.CompareString(text, "Page", true) == 0)
					{
						bool flag = true;
					}
					else
					{
						TreeNode treeNode = new TreeNode();
						bool flag;
						object obj;
						if (flag)
						{
							obj = new TopicPageProperty();
						}
						else
						{
							obj = new TopicLinkProperty();
						}
						O__OO0__O.oO_OO0.OOoOO.(RuntimeHelpers.GetObjectValue(obj), text, '\t');
						treeNode.Tag = RuntimeHelpers.GetObjectValue(obj);
						if (flag)
						{
							this.o0oo0oo0oOO._o.().Nodes.Add(treeNode);
							treeNode.Text = ((TopicPageProperty)obj).Text;
						}
						else
						{
							this.o0oo0oo0oOO._o.().Nodes[this.o0oo0oo0oOO._o.().Nodes.Count - 1].Nodes.Add(treeNode);
							treeNode.Text = ((TopicLinkProperty)obj).Text;
						}
						flag = false;
					}
				}
			}
		}

		// Token: 0x060040CE RID: 16590 RVA: 0x001BFFD7 File Offset: 0x001BE1D7
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			if (this.o0oo0oo0oOO._o.().SelectedNode == null)
			{
				this.o0oo0oo0oOO._o.().SelectedObject = null;
				return;
			}
			this.o0oo0oo0oOO._o.().SelectedObject = RuntimeHelpers.GetObjectValue(this.o0oo0oo0oOO._o.().SelectedNode.Tag);
		}

		// Token: 0x060040CF RID: 16591 RVA: 0x001C0013 File Offset: 0x001BE213
		private void <<EMPTY_NAME>>(object A_0, PropertyTabChangedEventArgs A_1)
		{
		}

		// Token: 0x060040D0 RID: 16592 RVA: 0x001C0015 File Offset: 0x001BE215
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
		{
			if (Operators.CompareString(A_1.ChangedItem.Label, "标题", true) == 0)
			{
				this.o0oo0oo0oOO._o.().SelectedNode.Text = A_1.ChangedItem.Value.ToString();
			}
		}

		// Token: 0x060040D1 RID: 16593 RVA: 0x001C004F File Offset: 0x001BE24F
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001AE3 RID: 6883
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001AE4 RID: 6884
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001AE5 RID: 6885
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001AE6 RID: 6886
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001AE7 RID: 6887
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001AE8 RID: 6888
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001AE9 RID: 6889
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x04001AEA RID: 6890
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x04001AEB RID: 6891
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001AEC RID: 6892
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}

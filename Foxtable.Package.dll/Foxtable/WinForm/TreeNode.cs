using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020003C4 RID: 964
	[ComVisible(true)]
	public class TreeNode : CustomTreeNodeProperty
	{
		// Token: 0x06003D8E RID: 15758 RVA: 0x001AC8E0 File Offset: 0x001AAAE0
		internal TreeNode(oOOoO_ A_0) : base(A_0)
		{
			this.oO00_Oo.o00. = A_0;
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06003D8F RID: 15759 RVA: 0x001AC8F0 File Offset: 0x001AAAF0
		public TreeNodes Nodes
		{
			get
			{
				if (this.a == null)
				{
					Interlocked.CompareExchange<StaticLocalInitFlag>(ref this.a, new StaticLocalInitFlag(), null);
				}
				bool flag = false;
				try
				{
					Monitor.Enter(this.a, ref flag);
					if (this.a.State == 0)
					{
						this.a.State = 2;
						this.a = null;
					}
					else if (this.a.State == 2)
					{
						throw new IncompleteInitialization();
					}
				}
				finally
				{
					this.a.State = 1;
					if (flag)
					{
						Monitor.Exit(this.a);
					}
				}
				if (this.a == null)
				{
					this.a = new TreeNodes(this.oO0_.oo_o..Nodes);
				}
				return this.a;
			}
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06003D90 RID: 15760 RVA: 0x001AC9B0 File Offset: 0x001AABB0
		public TreeNode ParentNode
		{
			get
			{
				TreeNode result;
				if (this.oO00_Oo.o00..Parent != null)
				{
					result = new TreeNode((oOOoO_)this.oO00_Oo.o00..Parent);
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06003D91 RID: 15761 RVA: 0x001AC9E5 File Offset: 0x001AABE5
		public bool HasChdren
		{
			get
			{
				return this.oO0_.oo_o..GetNodeCount(false) > 0;
			}
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06003D92 RID: 15762 RVA: 0x001AC9F6 File Offset: 0x001AABF6
		public string FullPath
		{
			get
			{
				return this.oO0_.oo_o..FullPath;
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06003D93 RID: 15763 RVA: 0x001ACA04 File Offset: 0x001AAC04
		public string FullName
		{
			get
			{
				string text = this.oO00_Oo.o00..Name;
				for (TreeNode parent = this.oO00_Oo.o00..Parent; parent != null; parent = parent.Parent)
				{
					text = parent.Name + this.oO0_.oo_o..TreeView.PathSeparator + text;
				}
				return text;
			}
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06003D94 RID: 15764 RVA: 0x001ACA53 File Offset: 0x001AAC53
		public bool IsExpanded
		{
			get
			{
				return this.oO0_.oo_o..IsExpanded;
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06003D95 RID: 15765 RVA: 0x001ACA60 File Offset: 0x001AAC60
		public bool IsSelected
		{
			get
			{
				return this.oO0_.oo_o..IsSelected;
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06003D96 RID: 15766 RVA: 0x001ACA6D File Offset: 0x001AAC6D
		// (set) Token: 0x06003D97 RID: 15767 RVA: 0x001ACA7A File Offset: 0x001AAC7A
		public string IconFile
		{
			get
			{
				return this.oO0_.oo_o..ImageFile;
			}
			set
			{
				this.oO0_.oo_o..ImageFile = value;
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06003D98 RID: 15768 RVA: 0x001ACA88 File Offset: 0x001AAC88
		// (set) Token: 0x06003D99 RID: 15769 RVA: 0x001ACA95 File Offset: 0x001AAC95
		public string SelectedIconFile
		{
			get
			{
				return this.oO0_.oo_o..o0_0.0_0O_o.();
			}
			set
			{
				this.oO0_.oo_o..o_.o0o.(value);
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06003D9A RID: 15770 RVA: 0x001ACAA3 File Offset: 0x001AACA3
		public int Level
		{
			get
			{
				return this.oO0_.oo_o..Level;
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06003D9B RID: 15771 RVA: 0x001ACAB0 File Offset: 0x001AACB0
		public TreeNode BaseNode
		{
			get
			{
				return this.oO00_Oo.o00.;
			}
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x001ACAB8 File Offset: 0x001AACB8
		public void Expand()
		{
			this.oO0_.oo_o..Expand();
		}

		// Token: 0x06003D9D RID: 15773 RVA: 0x001ACAC5 File Offset: 0x001AACC5
		public void ExpandAll()
		{
			this.oO0_.oo_o..ExpandAll();
		}

		// Token: 0x06003D9E RID: 15774 RVA: 0x001ACAD2 File Offset: 0x001AACD2
		public void Collapse()
		{
			this.oO0_.oo_o..Collapse(true);
		}

		// Token: 0x06003D9F RID: 15775 RVA: 0x001ACAE0 File Offset: 0x001AACE0
		public void CollapseAll()
		{
			this.oO0_.oo_o..Collapse(false);
		}

		// Token: 0x06003DA0 RID: 15776 RVA: 0x001ACAEE File Offset: 0x001AACEE
		public void Toggle()
		{
			this.oO0_.oo_o..Toggle();
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x001ACAFB File Offset: 0x001AACFB
		public void Remove()
		{
			this.oO0_.oo_o..Remove();
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x001ACB08 File Offset: 0x001AAD08
		public void EnsureVisible()
		{
			this.oO0_.oo_o..EnsureVisible();
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06003DA3 RID: 15779 RVA: 0x001ACB15 File Offset: 0x001AAD15
		public int Index
		{
			get
			{
				return this.oO00_Oo.o00..Index;
			}
		}

		// Token: 0x06003DA4 RID: 15780 RVA: 0x001ACB24 File Offset: 0x001AAD24
		public void MoveUp()
		{
			if (this.oO0_.oo_o..Index != 0)
			{
				int index = this.oO0_.oo_o..Index;
				TreeNodeCollection nodes;
				if (this.oO0_.oo_o..Parent == null)
				{
					nodes = this.oO0_.oo_o..TreeView.Nodes;
				}
				else
				{
					nodes = this.oO0_.oo_o..Parent.Nodes;
				}
				nodes.Remove(this.oO0_.oo_o.);
				nodes.Insert(index - 1, this.oO0_.oo_o.);
				this.oO0_.oo_o..TreeView.SelectedNode = this.oO0_.oo_o.;
			}
		}

		// Token: 0x06003DA5 RID: 15781 RVA: 0x001ACBAC File Offset: 0x001AADAC
		public void MoveDown()
		{
			int index = this.oO0_.oo_o..Index;
			TreeNodeCollection nodes;
			if (this.oO0_.oo_o..Parent == null)
			{
				nodes = this.oO0_.oo_o..TreeView.Nodes;
			}
			else
			{
				nodes = this.oO0_.oo_o..Parent.Nodes;
			}
			if (index != nodes.Count - 1)
			{
				nodes.Remove(this.oO0_.oo_o.);
				nodes.Insert(index + 1, this.oO0_.oo_o.);
				this.oO0_.oo_o..TreeView.SelectedNode = this.oO0_.oo_o.;
			}
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x001ACC34 File Offset: 0x001AAE34
		public void MoveLeft()
		{
			TreeNode oO0_.oo_o. = this.oO0_.oo_o.;
			if (oO0_.oo_o..Level != 0)
			{
				int index = oO0_.oo_o..Parent.Index + 1;
				TreeNodeCollection nodes;
				if (oO0_.oo_o..Parent.Level == 0)
				{
					nodes = oO0_.oo_o..TreeView.Nodes;
				}
				else
				{
					nodes = oO0_.oo_o..Parent.Parent.Nodes;
				}
				oO0_.oo_o..Parent.Nodes.Remove(oO0_.oo_o.);
				nodes.Insert(index, oO0_.oo_o.);
				oO0_.oo_o..TreeView.SelectedNode = oO0_.oo_o.;
			}
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x001ACCB0 File Offset: 0x001AAEB0
		public void MoveRight()
		{
			TreeNode oO0_.oo_o. = this.oO0_.oo_o.;
			if (oO0_.oo_o..Index != 0)
			{
				TreeNodeCollection nodes = oO0_.oo_o..PrevNode.Nodes;
				if (oO0_.oo_o..Parent != null)
				{
					oO0_.oo_o..Parent.Nodes.Remove(oO0_.oo_o.);
				}
				else
				{
					oO0_.oo_o..TreeView.Nodes.Remove(oO0_.oo_o.);
				}
				nodes.Add(oO0_.oo_o.);
				oO0_.oo_o..TreeView.SelectedNode = oO0_.oo_o.;
			}
		}

		// Token: 0x06003DA8 RID: 15784 RVA: 0x001ACD18 File Offset: 0x001AAF18
		public void Delete()
		{
			TreeNodeCollection nodes;
			if (this.oO0_.oo_o..Parent == null)
			{
				nodes = this.oO0_.oo_o..TreeView.Nodes;
			}
			else
			{
				nodes = this.oO0_.oo_o..Parent.Nodes;
			}
			nodes.Remove(this.oO0_.oo_o.);
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x001ACD64 File Offset: 0x001AAF64
		public void SetChildrenChecked(bool Checked, bool TopLevel = false)
		{
			try
			{
				foreach (TreeNode treeNode in this.Nodes)
				{
					if (treeNode.Checked != Checked)
					{
						treeNode.Checked = Checked;
					}
					if (!TopLevel)
					{
						treeNode.SetChildrenChecked(Checked, TopLevel);
					}
				}
			}
			finally
			{
				IEnumerator<TreeNode> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06003DAA RID: 15786 RVA: 0x001ACDC8 File Offset: 0x001AAFC8
		public List<TreeNode> AllNodes
		{
			get
			{
				List<TreeNode> list = new List<TreeNode>();
				oooO0.o_0o_.oOOoo0o.(this.oO00_Oo.o00..Nodes, list);
				return list;
			}
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06003DAB RID: 15787 RVA: 0x001ACDF0 File Offset: 0x001AAFF0
		public DataRow DataRow
		{
			get
			{
				DataRow result;
				if (this.oO0_.oo_o..Tag != null && this.oO0_.oo_o..Tag is DataRow)
				{
					result = new DataRow((DataRow)this.oO0_.oo_o..Tag);
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x0400192A RID: 6442
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x0400192B RID: 6443
		private TreeNodes a;

		// Token: 0x0400192C RID: 6444
		private StaticLocalInitFlag a;
	}
}

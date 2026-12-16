using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020003D4 RID: 980
	[ComVisible(true)]
	public class TreeNode : CustomTreeNodeProperty
	{
		// Token: 0x06003FFB RID: 16379 RVA: 0x001D2284 File Offset: 0x001D0484
		internal TreeNode(oOOoO_ A_0) : base(A_0)
		{
			this.oO00_Oo.o00. = A_0;
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06003FFC RID: 16380 RVA: 0x001D2294 File Offset: 0x001D0494
		public TreeNodes Nodes
		{
			get
			{
				if (this.oO00_Oo.o00. == null)
				{
					Interlocked.CompareExchange<StaticLocalInitFlag>(ref this.oO00_Oo.o00., new StaticLocalInitFlag(), null);
				}
				bool flag = false;
				try
				{
					Monitor.Enter(this.oO00_Oo.o00., ref flag);
					if (this.oO00_Oo.o00..State == 0)
					{
						this.oO00_Oo.o00..State = 2;
						this.oO00_Oo.o00. = null;
					}
					else if (this.oO00_Oo.o00..State == 2)
					{
						throw new IncompleteInitialization();
					}
				}
				finally
				{
					this.oO00_Oo.o00..State = 1;
					if (flag)
					{
						Monitor.Exit(this.oO00_Oo.o00.);
					}
				}
				if (this.oO00_Oo.o00. == null)
				{
					this.oO00_Oo.o00. = new TreeNodes(this.oO0_.oo_o..Nodes);
				}
				return this.oO00_Oo.o00.;
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06003FFD RID: 16381 RVA: 0x001D2354 File Offset: 0x001D0554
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

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06003FFE RID: 16382 RVA: 0x001D2389 File Offset: 0x001D0589
		public bool HasChdren
		{
			get
			{
				return this.oO0_.oo_o..GetNodeCount(false) > 0;
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06003FFF RID: 16383 RVA: 0x001D239A File Offset: 0x001D059A
		public string FullPath
		{
			get
			{
				return this.oO0_.oo_o..FullPath;
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06004000 RID: 16384 RVA: 0x001D23A8 File Offset: 0x001D05A8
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

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06004001 RID: 16385 RVA: 0x001D23F7 File Offset: 0x001D05F7
		public bool IsExpanded
		{
			get
			{
				return this.oO0_.oo_o..IsExpanded;
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06004002 RID: 16386 RVA: 0x001D2404 File Offset: 0x001D0604
		public bool IsSelected
		{
			get
			{
				return this.oO0_.oo_o..IsSelected;
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06004003 RID: 16387 RVA: 0x001D2411 File Offset: 0x001D0611
		// (set) Token: 0x06004004 RID: 16388 RVA: 0x001D241E File Offset: 0x001D061E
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

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06004005 RID: 16389 RVA: 0x001D242C File Offset: 0x001D062C
		// (set) Token: 0x06004006 RID: 16390 RVA: 0x001D2439 File Offset: 0x001D0639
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

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06004007 RID: 16391 RVA: 0x001D2447 File Offset: 0x001D0647
		public int Level
		{
			get
			{
				return this.oO0_.oo_o..Level;
			}
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06004008 RID: 16392 RVA: 0x001D2454 File Offset: 0x001D0654
		public TreeNode BaseNode
		{
			get
			{
				return this.oO00_Oo.o00.;
			}
		}

		// Token: 0x06004009 RID: 16393 RVA: 0x001D245C File Offset: 0x001D065C
		public void Expand()
		{
			this.oO0_.oo_o..Expand();
		}

		// Token: 0x0600400A RID: 16394 RVA: 0x001D2469 File Offset: 0x001D0669
		public void ExpandAll()
		{
			this.oO0_.oo_o..ExpandAll();
		}

		// Token: 0x0600400B RID: 16395 RVA: 0x001D2476 File Offset: 0x001D0676
		public void Collapse()
		{
			this.oO0_.oo_o..Collapse(true);
		}

		// Token: 0x0600400C RID: 16396 RVA: 0x001D2484 File Offset: 0x001D0684
		public void CollapseAll()
		{
			this.oO0_.oo_o..Collapse(false);
		}

		// Token: 0x0600400D RID: 16397 RVA: 0x001D2492 File Offset: 0x001D0692
		public void Toggle()
		{
			this.oO0_.oo_o..Toggle();
		}

		// Token: 0x0600400E RID: 16398 RVA: 0x001D249F File Offset: 0x001D069F
		public void Remove()
		{
			this.oO0_.oo_o..Remove();
		}

		// Token: 0x0600400F RID: 16399 RVA: 0x001D24AC File Offset: 0x001D06AC
		public void EnsureVisible()
		{
			this.oO0_.oo_o..EnsureVisible();
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06004010 RID: 16400 RVA: 0x001D24B9 File Offset: 0x001D06B9
		public int Index
		{
			get
			{
				return this.oO00_Oo.o00..Index;
			}
		}

		// Token: 0x06004011 RID: 16401 RVA: 0x001D24C8 File Offset: 0x001D06C8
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

		// Token: 0x06004012 RID: 16402 RVA: 0x001D2550 File Offset: 0x001D0750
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

		// Token: 0x06004013 RID: 16403 RVA: 0x001D25D8 File Offset: 0x001D07D8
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

		// Token: 0x06004014 RID: 16404 RVA: 0x001D2654 File Offset: 0x001D0854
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

		// Token: 0x06004015 RID: 16405 RVA: 0x001D26BC File Offset: 0x001D08BC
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

		// Token: 0x06004016 RID: 16406 RVA: 0x001D2708 File Offset: 0x001D0908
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

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06004017 RID: 16407 RVA: 0x001D276C File Offset: 0x001D096C
		public List<TreeNode> AllNodes
		{
			get
			{
				List<TreeNode> list = new List<TreeNode>();
				oooO0.o_0o_.oOOoo0o.(this.oO00_Oo.o00..Nodes, list);
				return list;
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06004018 RID: 16408 RVA: 0x001D2794 File Offset: 0x001D0994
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

		// Token: 0x040019FA RID: 6650
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x040019FB RID: 6651
		private TreeNodes <<EMPTY_NAME>>;

		// Token: 0x040019FC RID: 6652
		private StaticLocalInitFlag <<EMPTY_NAME>>;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x0200053C RID: 1340
	[ComVisible(true)]
	public class TreeNodes : IEnumerable<TreeNode>
	{
		// Token: 0x060059ED RID: 23021 RVA: 0x002612E4 File Offset: 0x0025F4E4
		public TreeNodes(TreeNodeCollection A_0)
		{
			this.oO00_Oo.o00. = A_0;
		}

		// Token: 0x17001537 RID: 5431
		public TreeNode this[int Index]
		{
			get
			{
				return new TreeNode((oOOoO_)this.oO00_Oo.o00.[Index]);
			}
		}

		// Token: 0x17001538 RID: 5432
		public TreeNode this[string Name]
		{
			get
			{
				TreeNode treeNode = this.oO00_Oo.o00.[Name];
				TreeNode result;
				if (treeNode == null)
				{
					result = null;
				}
				else
				{
					result = new TreeNode((oOOoO_)treeNode);
				}
				return result;
			}
		}

		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x060059F0 RID: 23024 RVA: 0x0026133A File Offset: 0x0025F53A
		public int Count
		{
			get
			{
				return this.oO00_Oo.o00..Count;
			}
		}

		// Token: 0x060059F1 RID: 23025 RVA: 0x00261347 File Offset: 0x0025F547
		public void Clear()
		{
			this.oO00_Oo.o00..Clear();
		}

		// Token: 0x060059F2 RID: 23026 RVA: 0x00261354 File Offset: 0x0025F554
		public TreeNode Add(string Name)
		{
			return this.Add(Name, Name);
		}

		// Token: 0x060059F3 RID: 23027 RVA: 0x00261360 File Offset: 0x0025F560
		public TreeNode Add(string Name, string Text)
		{
			oOOoO_ oOOoO_ = new oOOoO_();
			oOOoO_.Name = Name;
			oOOoO_.Text = Text;
			this.oO00_Oo.o00..Add(oOOoO_);
			return new TreeNode(oOOoO_);
		}

		// Token: 0x060059F4 RID: 23028 RVA: 0x00261394 File Offset: 0x0025F594
		public TreeNode Add(string Name, string Text, string ImageFile)
		{
			oOOoO_ oOOoO_ = new oOOoO_();
			this.oO00_Oo.o00..Add(oOOoO_);
			oOOoO_.Name = Name;
			oOOoO_.Text = Text;
			oOOoO_.ImageFile = ImageFile;
			return new TreeNode(oOOoO_);
		}

		// Token: 0x060059F5 RID: 23029 RVA: 0x002613CF File Offset: 0x0025F5CF
		public TreeNode Insert(string Name, int Index)
		{
			return this.Insert(Name, Name, Index);
		}

		// Token: 0x060059F6 RID: 23030 RVA: 0x002613DC File Offset: 0x0025F5DC
		public TreeNode Insert(string Name, string Text, int Index)
		{
			oOOoO_ oOOoO_ = new oOOoO_();
			oOOoO_.Name = Name;
			oOOoO_.Text = Text;
			this.oO00_Oo.o00..Insert(Index, oOOoO_);
			return new TreeNode(oOOoO_);
		}

		// Token: 0x060059F7 RID: 23031 RVA: 0x00261410 File Offset: 0x0025F610
		public TreeNode Insert(string Name, string Text, string ImageFile, int Index)
		{
			oOOoO_ oOOoO_ = new oOOoO_();
			this.oO00_Oo.o00..Insert(Index, oOOoO_);
			oOOoO_.Name = Name;
			oOOoO_.Text = Text;
			oOOoO_.ImageFile = ImageFile;
			return new TreeNode(oOOoO_);
		}

		// Token: 0x060059F8 RID: 23032 RVA: 0x0026144C File Offset: 0x0025F64C
		public bool Contains(string Name)
		{
			return this.oO00_Oo.o00..ContainsKey(Name);
		}

		// Token: 0x060059F9 RID: 23033 RVA: 0x0026145A File Offset: 0x0025F65A
		public void Remove(TreeNode Node)
		{
			this.oO00_Oo.o00..Remove(Node.BaseNode);
		}

		// Token: 0x060059FA RID: 23034 RVA: 0x0026146D File Offset: 0x0025F66D
		public void RemoveAt(int Index)
		{
			this.oO00_Oo.o00..RemoveAt(Index);
		}

		// Token: 0x060059FB RID: 23035 RVA: 0x0026147B File Offset: 0x0025F67B
		public IEnumerator<TreeNode> GetEnumerator()
		{
			return new ooO_O(this.oO00_Oo.o00.);
		}

		// Token: 0x060059FC RID: 23036 RVA: 0x00261488 File Offset: 0x0025F688
		public IEnumerator GetEnumerator1()
		{
			return new ooO_O(this.oO00_Oo.o00.);
		}

		// Token: 0x04002338 RID: 9016
		private TreeNodeCollection <<EMPTY_NAME>>;
	}
}

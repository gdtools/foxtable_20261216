using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x02000529 RID: 1321
	[ComVisible(true)]
	public class TreeNodes : IEnumerable<TreeNode>
	{
		// Token: 0x06005703 RID: 22275 RVA: 0x0022442C File Offset: 0x0022262C
		public TreeNodes(TreeNodeCollection A_0)
		{
			this.oO00_Oo.o00. = A_0;
		}

		// Token: 0x17001532 RID: 5426
		public TreeNode this[int Index]
		{
			get
			{
				return new TreeNode((oOOoO_)this.oO00_Oo.o00.[Index]);
			}
		}

		// Token: 0x17001533 RID: 5427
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

		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x06005706 RID: 22278 RVA: 0x00224482 File Offset: 0x00222682
		public int Count
		{
			get
			{
				return this.oO00_Oo.o00..Count;
			}
		}

		// Token: 0x06005707 RID: 22279 RVA: 0x0022448F File Offset: 0x0022268F
		public void Clear()
		{
			this.oO00_Oo.o00..Clear();
		}

		// Token: 0x06005708 RID: 22280 RVA: 0x0022449C File Offset: 0x0022269C
		public TreeNode Add(string Name)
		{
			return this.Add(Name, Name);
		}

		// Token: 0x06005709 RID: 22281 RVA: 0x002244A8 File Offset: 0x002226A8
		public TreeNode Add(string Name, string Text)
		{
			oOOoO_ oOOoO_ = new oOOoO_();
			oOOoO_.Name = Name;
			oOOoO_.Text = Text;
			this.oO00_Oo.o00..Add(oOOoO_);
			return new TreeNode(oOOoO_);
		}

		// Token: 0x0600570A RID: 22282 RVA: 0x002244DC File Offset: 0x002226DC
		public TreeNode Add(string Name, string Text, string ImageFile)
		{
			oOOoO_ oOOoO_ = new oOOoO_();
			this.oO00_Oo.o00..Add(oOOoO_);
			oOOoO_.Name = Name;
			oOOoO_.Text = Text;
			oOOoO_.ImageFile = ImageFile;
			return new TreeNode(oOOoO_);
		}

		// Token: 0x0600570B RID: 22283 RVA: 0x00224517 File Offset: 0x00222717
		public TreeNode Insert(string Name, int Index)
		{
			return this.Insert(Name, Name, Index);
		}

		// Token: 0x0600570C RID: 22284 RVA: 0x00224524 File Offset: 0x00222724
		public TreeNode Insert(string Name, string Text, int Index)
		{
			oOOoO_ oOOoO_ = new oOOoO_();
			oOOoO_.Name = Name;
			oOOoO_.Text = Text;
			this.oO00_Oo.o00..Insert(Index, oOOoO_);
			return new TreeNode(oOOoO_);
		}

		// Token: 0x0600570D RID: 22285 RVA: 0x00224558 File Offset: 0x00222758
		public TreeNode Insert(string Name, string Text, string ImageFile, int Index)
		{
			oOOoO_ oOOoO_ = new oOOoO_();
			this.oO00_Oo.o00..Insert(Index, oOOoO_);
			oOOoO_.Name = Name;
			oOOoO_.Text = Text;
			oOOoO_.ImageFile = ImageFile;
			return new TreeNode(oOOoO_);
		}

		// Token: 0x0600570E RID: 22286 RVA: 0x00224594 File Offset: 0x00222794
		public bool Contains(string Name)
		{
			return this.oO00_Oo.o00..ContainsKey(Name);
		}

		// Token: 0x0600570F RID: 22287 RVA: 0x002245A2 File Offset: 0x002227A2
		public void Remove(TreeNode Node)
		{
			this.oO00_Oo.o00..Remove(Node.BaseNode);
		}

		// Token: 0x06005710 RID: 22288 RVA: 0x002245B5 File Offset: 0x002227B5
		public void RemoveAt(int Index)
		{
			this.oO00_Oo.o00..RemoveAt(Index);
		}

		// Token: 0x06005711 RID: 22289 RVA: 0x002245C3 File Offset: 0x002227C3
		public IEnumerator<TreeNode> GetEnumerator()
		{
			return new ooO_O(this.oO00_Oo.o00.);
		}

		// Token: 0x06005712 RID: 22290 RVA: 0x002245D0 File Offset: 0x002227D0
		public IEnumerator GetEnumerator1()
		{
			return new ooO_O(this.oO00_Oo.o00.);
		}

		// Token: 0x04002246 RID: 8774
		private TreeNodeCollection <<EMPTY_NAME>>;
	}
}

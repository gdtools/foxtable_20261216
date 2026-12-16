using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003AD RID: 941
	internal class oOOoO_ : TreeNode
	{
		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06003D56 RID: 15702 RVA: 0x001BD5DF File Offset: 0x001BB7DF
		// (set) Token: 0x06003D57 RID: 15703 RVA: 0x001BD5E8 File Offset: 0x001BB7E8
		public string ImageFile
		{
			get
			{
				return this.oO0_.oo_o.;
			}
			set
			{
				if (Operators.CompareString(base.SelectedImageKey, base.ImageKey, true) == 0 && Operators.CompareString(this.O0o.0OOO_0., "", true) == 0)
				{
					base.SelectedImageKey = "";
				}
				base.ImageKey = "";
				if (Operators.CompareString(this.oO0_.oo_o., value, true) != 0 && Operators.CompareString(this.oO0_.oo_o., "", true) > 0 && !O_0_OoOoO.O__o0O__oO._.(base.TreeView, base.TreeView.Nodes, this.oO0_.oo_o.))
				{
					base.TreeView.ImageList.Images.RemoveByKey(this.ImageFile);
				}
				this.oO0_.oo_o. = value;
				this.oO0_.oo_o.();
			}
		}

		// Token: 0x06003D58 RID: 15704 RVA: 0x001BD69B File Offset: 0x001BB89B
		public string <<EMPTY_NAME>>()
		{
			return this.O0o.0OOO_0.;
		}

		// Token: 0x06003D59 RID: 15705 RVA: 0x001BD6A4 File Offset: 0x001BB8A4
		public void <<EMPTY_NAME>>(string A_0)
		{
			if (Operators.CompareString(base.ImageKey, base.SelectedImageKey, true) == 0 && Operators.CompareString(this.oO0_.oo_o., "", true) == 0)
			{
				base.ImageKey = "";
			}
			base.SelectedImageKey = "";
			if (Operators.CompareString(this.O0o.0OOO_0., A_0, true) != 0 && Operators.CompareString(this.O0o.0OOO_0., "", true) > 0 && !O_0_OoOoO.O__o0O__oO._.(base.TreeView, base.TreeView.Nodes, this.O0o.0OOO_0.))
			{
				base.TreeView.ImageList.Images.RemoveByKey(this.o0_0.0_0O_o.());
			}
			this.O0o.0OOO_0. = A_0;
			this.oO0_.oo_o.();
		}

		// Token: 0x06003D5A RID: 15706 RVA: 0x001BD758 File Offset: 0x001BB958
		private void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.ImageFile, "", true) > 0 || Operators.CompareString(this.o0_0.0_0O_o.(), "", true) > 0)
			{
				ImageList imageList;
				if (base.TreeView.ImageList == null)
				{
					imageList = new ImageList();
					base.TreeView.ImageList = imageList;
				}
				else
				{
					imageList = base.TreeView.ImageList;
				}
				if (Operators.CompareString(this.ImageFile, "", true) > 0 && !imageList.Images.Keys.Contains(this.ImageFile))
				{
					Image image = OO_00oOO.GetImage(this.ImageFile);
					if (image != null)
					{
						imageList.Images.Add(this.ImageFile, image);
					}
				}
				if (Operators.CompareString(this.o0_0.0_0O_o.(), "", true) > 0 && !imageList.Images.Keys.Contains(this.o0_0.0_0O_o.()))
				{
					Image image2 = OO_00oOO.GetImage(this.o0_0.0_0O_o.());
					if (image2 != null)
					{
						imageList.Images.Add(this.o0_0.0_0O_o.(), image2);
					}
				}
				if (Operators.CompareString(this.ImageFile, "", true) > 0)
				{
					base.ImageKey = this.ImageFile;
				}
				else if (Operators.CompareString(this.o0_0.0_0O_o.(), "", true) > 0)
				{
					base.ImageKey = this.o0_0.0_0O_o.();
				}
				else
				{
					base.ImageKey = string.Empty;
				}
				if (Operators.CompareString(this.o0_0.0_0O_o.(), "", true) > 0)
				{
					base.SelectedImageKey = this.o0_0.0_0O_o.();
				}
				else if (Operators.CompareString(this.ImageFile, "", true) > 0)
				{
					base.SelectedImageKey = this.ImageFile;
				}
				else
				{
					base.SelectedImageKey = string.Empty;
				}
				if (base.TreeView.ImageList != null && base.TreeView.ImageList.Images.Count == 0)
				{
					base.TreeView.ImageList = null;
				}
			}
			else
			{
				base.ImageKey = string.Empty;
				base.SelectedImageKey = string.Empty;
				if (base.TreeView.ImageList != null && base.TreeView.ImageList.Images.Count == 0)
				{
					base.TreeView.ImageList = null;
					return;
				}
			}
		}

		// Token: 0x04001927 RID: 6439
		private string <<EMPTY_NAME>>;

		// Token: 0x04001928 RID: 6440
		private string <<EMPTY_NAME>>;
	}
}

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x02000180 RID: 384
	[ComVisible(true)]
	[o_00__("3220")]
	public class StripItem
	{
		// Token: 0x0600124A RID: 4682 RVA: 0x00081073 File Offset: 0x0007F273
		internal StripItem(ToolStripItem A_0, Form A_1)
		{
			this.ooO_O0oo.oO. = A_0;
			this.ooO_O0oo.oO. = A_1;
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600124B RID: 4683 RVA: 0x00081089 File Offset: 0x0007F289
		public string Name
		{
			get
			{
				return this.ooO_O0oo.oO..Name;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x00081096 File Offset: 0x0007F296
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x000810A3 File Offset: 0x0007F2A3
		public string Text
		{
			get
			{
				return this.ooO_O0oo.oO..Text;
			}
			set
			{
				this.ooO_O0oo.oO..Text = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x000810B4 File Offset: 0x0007F2B4
		public StripItem ParentItem
		{
			get
			{
				StripItem result;
				if (this.ooO_O0oo.oO..OwnerItem != null)
				{
					result = new StripItem(this.ooO_O0oo.oO..OwnerItem, this.ooO_O0oo.oO.);
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x0600124F RID: 4687 RVA: 0x000810EA File Offset: 0x0007F2EA
		// (set) Token: 0x06001250 RID: 4688 RVA: 0x000810FA File Offset: 0x0007F2FA
		public bool DisplayText
		{
			get
			{
				return this.ooO_O0oo.oO..DisplayStyle == ToolStripItemDisplayStyle.ImageAndText;
			}
			set
			{
				if (value)
				{
					this.ooO_O0oo.oO..DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
					return;
				}
				this.ooO_O0oo.oO..DisplayStyle = ToolStripItemDisplayStyle.Image;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x00081118 File Offset: 0x0007F318
		public int Index
		{
			get
			{
				int result;
				if (this.ooO_O0oo.oO..Owner != null)
				{
					result = this.ooO_O0oo.oO..Owner.Items.IndexOf(this.ooO_O0oo.oO.);
				}
				else
				{
					result = -1;
				}
				return result;
			}
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x00081153 File Offset: 0x0007F353
		public void PerformClick()
		{
			this.ooO_O0oo.oO..PerformClick();
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x00081160 File Offset: 0x0007F360
		// (set) Token: 0x06001254 RID: 4692 RVA: 0x00081182 File Offset: 0x0007F382
		public TextPositionEnum TextPosition
		{
			get
			{
				TextPositionEnum result;
				if (this.ooO_O0oo.oO..TextImageRelation == TextImageRelation.ImageBeforeText)
				{
					result = TextPositionEnum.Right;
				}
				else
				{
					result = TextPositionEnum.Bottom;
				}
				return result;
			}
			set
			{
				if (value == TextPositionEnum.Right)
				{
					this.ooO_O0oo.oO..TextImageRelation = TextImageRelation.ImageBeforeText;
					return;
				}
				this.ooO_O0oo.oO..TextImageRelation = TextImageRelation.ImageAboveText;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001255 RID: 4693 RVA: 0x000811A0 File Offset: 0x0007F3A0
		// (set) Token: 0x06001256 RID: 4694 RVA: 0x000811C2 File Offset: 0x0007F3C2
		public bool DockToRight
		{
			get
			{
				return this.ooO_O0oo.oO..Alignment == ToolStripItemAlignment.Right;
			}
			set
			{
				if (value)
				{
					this.ooO_O0oo.oO..Alignment = ToolStripItemAlignment.Right;
					return;
				}
				this.ooO_O0oo.oO..Alignment = ToolStripItemAlignment.Left;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x000811E0 File Offset: 0x0007F3E0
		// (set) Token: 0x06001258 RID: 4696 RVA: 0x000811ED File Offset: 0x0007F3ED
		public string ToolTip
		{
			get
			{
				return this.ooO_O0oo.oO..ToolTipText;
			}
			set
			{
				this.ooO_O0oo.oO..ToolTipText = value;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x000811FB File Offset: 0x0007F3FB
		// (set) Token: 0x0600125A RID: 4698 RVA: 0x00081208 File Offset: 0x0007F408
		public bool Visible
		{
			get
			{
				return this.ooO_O0oo.oO..Visible;
			}
			set
			{
				this.ooO_O0oo.oO..Visible = value;
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x00081216 File Offset: 0x0007F416
		// (set) Token: 0x0600125C RID: 4700 RVA: 0x00081223 File Offset: 0x0007F423
		public bool Enabled
		{
			get
			{
				return this.ooO_O0oo.oO..Enabled;
			}
			set
			{
				this.ooO_O0oo.oO..Enabled = value;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x0600125D RID: 4701 RVA: 0x00081234 File Offset: 0x0007F434
		// (set) Token: 0x0600125E RID: 4702 RVA: 0x00081264 File Offset: 0x0007F464
		public Keys ShortcutKeys
		{
			get
			{
				Keys result;
				if (this.ooO_O0oo.oO. is ToolStripMenuItem)
				{
					result = ((ToolStripMenuItem)this.ooO_O0oo.oO.).ShortcutKeys;
				}
				else
				{
					result = Keys.None;
				}
				return result;
			}
			set
			{
				if (this.ooO_O0oo.oO. is ToolStripMenuItem)
				{
					((ToolStripMenuItem)this.ooO_O0oo.oO.).ShortcutKeys = value;
				}
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x0600125F RID: 4703 RVA: 0x00081284 File Offset: 0x0007F484
		// (set) Token: 0x06001260 RID: 4704 RVA: 0x000812D0 File Offset: 0x0007F4D0
		public bool Checked
		{
			get
			{
				bool @checked;
				if (this.ooO_O0oo.oO. is ToolStripMenuItem)
				{
					@checked = ((ToolStripMenuItem)this.ooO_O0oo.oO.).Checked;
				}
				else if (this.ooO_O0oo.oO. is ToolStripButton)
				{
					@checked = ((ToolStripButton)this.ooO_O0oo.oO.).Checked;
				}
				return @checked;
			}
			set
			{
				if (this.ooO_O0oo.oO. is ToolStripMenuItem)
				{
					((ToolStripMenuItem)this.ooO_O0oo.oO.).Checked = value;
					return;
				}
				if (this.ooO_O0oo.oO. is ToolStripButton)
				{
					((ToolStripButton)this.ooO_O0oo.oO.).Checked = value;
				}
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001261 RID: 4705 RVA: 0x00081310 File Offset: 0x0007F510
		public StripItemCollection Items
		{
			get
			{
				StripItemCollection result;
				if (this.ooO_O0oo.oO. is ToolStripDropDownItem)
				{
					result = new StripItemCollection(((ToolStripDropDownItem)this.ooO_O0oo.oO.).DropDownItems, this.ooO_O0oo.oO.);
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x0008134B File Offset: 0x0007F54B
		public object BaseControl
		{
			get
			{
				return this.ooO_O0oo.oO.;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06001263 RID: 4707 RVA: 0x00081353 File Offset: 0x0007F553
		// (set) Token: 0x06001264 RID: 4708 RVA: 0x00081360 File Offset: 0x0007F560
		public Image Image
		{
			get
			{
				return this.ooO_O0oo.oO..Image;
			}
			set
			{
				this.ooO_O0oo.oO..Image = value;
			}
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x00081370 File Offset: 0x0007F570
		public void HideDropDown()
		{
			if (this.ooO_O0oo.oO. is ToolStripDropDownItem)
			{
				((ToolStripDropDownItem)this.ooO_O0oo.oO.).HideDropDown();
			}
			if (this.ooO_O0oo.oO..IsOnDropDown)
			{
				ToolStripItem ownerItem = this.ooO_O0oo.oO.;
				while (ownerItem.IsOnDropDown)
				{
					if (ownerItem.OwnerItem != null)
					{
						if (!(ownerItem.OwnerItem is ToolStripDropDownItem))
						{
							break;
						}
						ownerItem = ownerItem.OwnerItem;
						((ToolStripDropDownItem)ownerItem).HideDropDown();
					}
					else
					{
						if (ownerItem.Owner != null && ownerItem.Owner is ContextMenuStrip)
						{
							((ContextMenuStrip)ownerItem.Owner).Hide();
							return;
						}
						break;
					}
				}
			}
		}

		// Token: 0x04000700 RID: 1792
		private ToolStripItem <<EMPTY_NAME>>;

		// Token: 0x04000701 RID: 1793
		private Form <<EMPTY_NAME>>;
	}
}

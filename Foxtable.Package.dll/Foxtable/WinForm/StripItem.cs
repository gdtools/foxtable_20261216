using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x02000173 RID: 371
	[o_00__("3220")]
	[ComVisible(true)]
	public class StripItem
	{
		// Token: 0x06001144 RID: 4420 RVA: 0x0006BC3F File Offset: 0x00069E3F
		internal StripItem(ToolStripItem A_0, Form A_1)
		{
			this.ooO_O0oo.oO. = A_0;
			this.ooO_O0oo.oO. = A_1;
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x0006BC55 File Offset: 0x00069E55
		public string Name
		{
			get
			{
				return this.ooO_O0oo.oO..Name;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x0006BC62 File Offset: 0x00069E62
		// (set) Token: 0x06001147 RID: 4423 RVA: 0x0006BC6F File Offset: 0x00069E6F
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

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x0006BC80 File Offset: 0x00069E80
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

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x0006BCB6 File Offset: 0x00069EB6
		// (set) Token: 0x0600114A RID: 4426 RVA: 0x0006BCC6 File Offset: 0x00069EC6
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

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x0006BCE4 File Offset: 0x00069EE4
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

		// Token: 0x0600114C RID: 4428 RVA: 0x0006BD1F File Offset: 0x00069F1F
		public void PerformClick()
		{
			this.ooO_O0oo.oO..PerformClick();
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x0600114D RID: 4429 RVA: 0x0006BD2C File Offset: 0x00069F2C
		// (set) Token: 0x0600114E RID: 4430 RVA: 0x0006BD4E File Offset: 0x00069F4E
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

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0006BD6C File Offset: 0x00069F6C
		// (set) Token: 0x06001150 RID: 4432 RVA: 0x0006BD8E File Offset: 0x00069F8E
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

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001151 RID: 4433 RVA: 0x0006BDAC File Offset: 0x00069FAC
		// (set) Token: 0x06001152 RID: 4434 RVA: 0x0006BDB9 File Offset: 0x00069FB9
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

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x0006BDC7 File Offset: 0x00069FC7
		// (set) Token: 0x06001154 RID: 4436 RVA: 0x0006BDD4 File Offset: 0x00069FD4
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

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0006BDE2 File Offset: 0x00069FE2
		// (set) Token: 0x06001156 RID: 4438 RVA: 0x0006BDEF File Offset: 0x00069FEF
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

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001157 RID: 4439 RVA: 0x0006BE00 File Offset: 0x0006A000
		// (set) Token: 0x06001158 RID: 4440 RVA: 0x0006BE30 File Offset: 0x0006A030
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

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001159 RID: 4441 RVA: 0x0006BE50 File Offset: 0x0006A050
		// (set) Token: 0x0600115A RID: 4442 RVA: 0x0006BE9C File Offset: 0x0006A09C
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

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x0600115B RID: 4443 RVA: 0x0006BEDC File Offset: 0x0006A0DC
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

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x0006BF17 File Offset: 0x0006A117
		public object BaseControl
		{
			get
			{
				return this.ooO_O0oo.oO.;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600115D RID: 4445 RVA: 0x0006BF1F File Offset: 0x0006A11F
		// (set) Token: 0x0600115E RID: 4446 RVA: 0x0006BF2C File Offset: 0x0006A12C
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

		// Token: 0x0600115F RID: 4447 RVA: 0x0006BF3C File Offset: 0x0006A13C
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

		// Token: 0x0400068C RID: 1676
		private ToolStripItem <<EMPTY_NAME>>;

		// Token: 0x0400068D RID: 1677
		private Form <<EMPTY_NAME>>;
	}
}

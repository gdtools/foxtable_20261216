using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Xml;
using C1.Win.C1GanttView;

namespace Foxtable.WinForm
{
	// Token: 0x02000509 RID: 1289
	[ComVisible(true)]
	public class GanttView : Control
	{
		// Token: 0x06005424 RID: 21540 RVA: 0x002576B5 File Offset: 0x002558B5
		public GanttView(GanttView A_0) : base(A_0, ControlTypeEnum.GanttView)
		{
			this.OoOo0_o_Oo.O0. = A_0;
		}

		// Token: 0x17001280 RID: 4736
		// (set) Token: 0x06005425 RID: 21541 RVA: 0x002576C8 File Offset: 0x002558C8
		[Browsable(false)]
		public string Settings
		{
			set
			{
				((ISupportInitialize)this.OoOo0_o_Oo.O0.).BeginInit();
				this.OoOo0_o_Oo.O0..BeginUpdate();
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(value);
				((GanttView)base.BaseControl).LoadXml(xmlDocument);
				this.OoOo0_o_Oo.O0..EndUpdate();
				((ISupportInitialize)this.OoOo0_o_Oo.O0.).EndInit();
			}
		}

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x06005426 RID: 21542 RVA: 0x0025771F File Offset: 0x0025591F
		public C1GanttView GanttView
		{
			get
			{
				return (C1GanttView)base.BaseControl;
			}
		}

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x06005427 RID: 21543 RVA: 0x0025772C File Offset: 0x0025592C
		// (set) Token: 0x06005428 RID: 21544 RVA: 0x00257739 File Offset: 0x00255939
		public Color GridForeColor
		{
			get
			{
				return this.OoOo0_o_Oo.O0..GridForeColor;
			}
			set
			{
				this.OoOo0_o_Oo.O0..GridForeColor = value;
			}
		}

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06005429 RID: 21545 RVA: 0x00257747 File Offset: 0x00255947
		// (set) Token: 0x0600542A RID: 21546 RVA: 0x00257754 File Offset: 0x00255954
		public Color FixedForeColor
		{
			get
			{
				return this.OoOo0_o_Oo.O0..FixedForeColor;
			}
			set
			{
				this.OoOo0_o_Oo.O0..FixedForeColor = value;
			}
		}

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x0600542B RID: 21547 RVA: 0x00257762 File Offset: 0x00255962
		// (set) Token: 0x0600542C RID: 21548 RVA: 0x0025776F File Offset: 0x0025596F
		public Color FixedBackColor
		{
			get
			{
				return this.OoOo0_o_Oo.O0..FixedBackColor;
			}
			set
			{
				this.OoOo0_o_Oo.O0..FixedBackColor = value;
			}
		}

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x0600542D RID: 21549 RVA: 0x0025777D File Offset: 0x0025597D
		// (set) Token: 0x0600542E RID: 21550 RVA: 0x0025778A File Offset: 0x0025598A
		public Color CellBorderColor
		{
			get
			{
				return this.OoOo0_o_Oo.O0..CellBorderColor;
			}
			set
			{
				this.OoOo0_o_Oo.O0..CellBorderColor = value;
			}
		}

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x0600542F RID: 21551 RVA: 0x00257798 File Offset: 0x00255998
		// (set) Token: 0x06005430 RID: 21552 RVA: 0x002577A5 File Offset: 0x002559A5
		public Color FixedCellBorderColor
		{
			get
			{
				return this.OoOo0_o_Oo.O0..FixedCellBorderColor;
			}
			set
			{
				this.OoOo0_o_Oo.O0..FixedCellBorderColor = value;
			}
		}

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x06005431 RID: 21553 RVA: 0x002577B3 File Offset: 0x002559B3
		// (set) Token: 0x06005432 RID: 21554 RVA: 0x002577C0 File Offset: 0x002559C0
		public Color EmptyAreaBackColor
		{
			get
			{
				return this.OoOo0_o_Oo.O0..EmptyAreaBackColor;
			}
			set
			{
				this.OoOo0_o_Oo.O0..EmptyAreaBackColor = value;
			}
		}

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x06005433 RID: 21555 RVA: 0x002577CE File Offset: 0x002559CE
		// (set) Token: 0x06005434 RID: 21556 RVA: 0x002577DB File Offset: 0x002559DB
		public Color HighlightBackColor
		{
			get
			{
				return this.OoOo0_o_Oo.O0..HighlightBackColor;
			}
			set
			{
				this.OoOo0_o_Oo.O0..HighlightBackColor = value;
			}
		}

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x06005435 RID: 21557 RVA: 0x002577E9 File Offset: 0x002559E9
		// (set) Token: 0x06005436 RID: 21558 RVA: 0x002577F6 File Offset: 0x002559F6
		public Color HighlightForeColor
		{
			get
			{
				return this.OoOo0_o_Oo.O0..HighlightForeColor;
			}
			set
			{
				this.OoOo0_o_Oo.O0..HighlightForeColor = value;
			}
		}

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x06005437 RID: 21559 RVA: 0x00257804 File Offset: 0x00255A04
		// (set) Token: 0x06005438 RID: 21560 RVA: 0x00257811 File Offset: 0x00255A11
		public Color ToolbarBackColor
		{
			get
			{
				return this.OoOo0_o_Oo.O0..ToolbarBackColor;
			}
			set
			{
				this.OoOo0_o_Oo.O0..ToolbarBackColor = value;
			}
		}

		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x06005439 RID: 21561 RVA: 0x0025781F File Offset: 0x00255A1F
		// (set) Token: 0x0600543A RID: 21562 RVA: 0x0025782C File Offset: 0x00255A2C
		public Color SplitterColor
		{
			get
			{
				return this.OoOo0_o_Oo.O0..SplitterColor;
			}
			set
			{
				this.OoOo0_o_Oo.O0..SplitterColor = value;
			}
		}

		// Token: 0x040022B6 RID: 8886
		private GanttView <<EMPTY_NAME>>;
	}
}

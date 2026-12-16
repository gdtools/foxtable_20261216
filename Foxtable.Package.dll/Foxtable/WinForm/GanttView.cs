using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Xml;
using C1.Win.C1GanttView;

namespace Foxtable.WinForm
{
	// Token: 0x020004F6 RID: 1270
	[ComVisible(true)]
	public class GanttView : Control
	{
		// Token: 0x0600513A RID: 20794 RVA: 0x0021A7FD File Offset: 0x002189FD
		public GanttView(GanttView A_0) : base(A_0, ControlTypeEnum.GanttView)
		{
			this.OoOo0_o_Oo.O0. = A_0;
		}

		// Token: 0x1700127B RID: 4731
		// (set) Token: 0x0600513B RID: 20795 RVA: 0x0021A810 File Offset: 0x00218A10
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

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x0600513C RID: 20796 RVA: 0x0021A867 File Offset: 0x00218A67
		public C1GanttView GanttView
		{
			get
			{
				return (C1GanttView)base.BaseControl;
			}
		}

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x0600513D RID: 20797 RVA: 0x0021A874 File Offset: 0x00218A74
		// (set) Token: 0x0600513E RID: 20798 RVA: 0x0021A881 File Offset: 0x00218A81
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

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x0600513F RID: 20799 RVA: 0x0021A88F File Offset: 0x00218A8F
		// (set) Token: 0x06005140 RID: 20800 RVA: 0x0021A89C File Offset: 0x00218A9C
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

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06005141 RID: 20801 RVA: 0x0021A8AA File Offset: 0x00218AAA
		// (set) Token: 0x06005142 RID: 20802 RVA: 0x0021A8B7 File Offset: 0x00218AB7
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

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x06005143 RID: 20803 RVA: 0x0021A8C5 File Offset: 0x00218AC5
		// (set) Token: 0x06005144 RID: 20804 RVA: 0x0021A8D2 File Offset: 0x00218AD2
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

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x06005145 RID: 20805 RVA: 0x0021A8E0 File Offset: 0x00218AE0
		// (set) Token: 0x06005146 RID: 20806 RVA: 0x0021A8ED File Offset: 0x00218AED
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

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x06005147 RID: 20807 RVA: 0x0021A8FB File Offset: 0x00218AFB
		// (set) Token: 0x06005148 RID: 20808 RVA: 0x0021A908 File Offset: 0x00218B08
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

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06005149 RID: 20809 RVA: 0x0021A916 File Offset: 0x00218B16
		// (set) Token: 0x0600514A RID: 20810 RVA: 0x0021A923 File Offset: 0x00218B23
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

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x0600514B RID: 20811 RVA: 0x0021A931 File Offset: 0x00218B31
		// (set) Token: 0x0600514C RID: 20812 RVA: 0x0021A93E File Offset: 0x00218B3E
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

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x0600514D RID: 20813 RVA: 0x0021A94C File Offset: 0x00218B4C
		// (set) Token: 0x0600514E RID: 20814 RVA: 0x0021A959 File Offset: 0x00218B59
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

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x0600514F RID: 20815 RVA: 0x0021A967 File Offset: 0x00218B67
		// (set) Token: 0x06005150 RID: 20816 RVA: 0x0021A974 File Offset: 0x00218B74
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

		// Token: 0x040021C4 RID: 8644
		private GanttView <<EMPTY_NAME>>;
	}
}

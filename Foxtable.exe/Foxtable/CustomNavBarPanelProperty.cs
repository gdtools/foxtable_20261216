using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000411 RID: 1041
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CustomNavBarPanelProperty
	{
		// Token: 0x06004544 RID: 17732 RVA: 0x001F1BEA File Offset: 0x001EFDEA
		internal CustomNavBarPanelProperty(oo_0oooo0o A_0)
		{
			this.o.00__. = A_0;
		}

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06004545 RID: 17733 RVA: 0x001F1BF9 File Offset: 0x001EFDF9
		// (set) Token: 0x06004546 RID: 17734 RVA: 0x001F1C06 File Offset: 0x001EFE06
		[DefaultValue("")]
		public string Name
		{
			get
			{
				return this.o.00__..Name;
			}
			set
			{
				this.o.00__..Name = value;
			}
		}

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06004547 RID: 17735 RVA: 0x001F1C14 File Offset: 0x001EFE14
		// (set) Token: 0x06004548 RID: 17736 RVA: 0x001F1C26 File Offset: 0x001EFE26
		[DefaultValue("")]
		public string HeaderText
		{
			get
			{
				return this.o.00__..Button.PanelHeader;
			}
			set
			{
				this.o.00__..Button.PanelHeader = value;
			}
		}

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06004549 RID: 17737 RVA: 0x001F1C39 File Offset: 0x001EFE39
		// (set) Token: 0x0600454A RID: 17738 RVA: 0x001F1C4B File Offset: 0x001EFE4B
		public string ButtonText
		{
			get
			{
				return this.o.00__..Button.Text;
			}
			set
			{
				this.o.00__..Button.Text = value;
			}
		}

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x0600454B RID: 17739 RVA: 0x001F1C5E File Offset: 0x001EFE5E
		// (set) Token: 0x0600454C RID: 17740 RVA: 0x001F1C6B File Offset: 0x001EFE6B
		public string ButtonImageFile
		{
			get
			{
				return this.o.00__..ImageFile;
			}
			set
			{
				this.o.00__..ImageFile = value;
			}
		}

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x0600454D RID: 17741 RVA: 0x001F1C79 File Offset: 0x001EFE79
		// (set) Token: 0x0600454E RID: 17742 RVA: 0x001F1C86 File Offset: 0x001EFE86
		public string ButtonSmallImageFile
		{
			get
			{
				return this.o.00__..O.__O.();
			}
			set
			{
				this.o.00__..o.00__.(value);
			}
		}

		// Token: 0x04001C22 RID: 7202
		private oo_0oooo0o <<EMPTY_NAME>>;
	}
}

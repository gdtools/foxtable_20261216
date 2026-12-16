using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000401 RID: 1025
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CustomNavBarPanelProperty
	{
		// Token: 0x06004295 RID: 17045 RVA: 0x001C1EFE File Offset: 0x001C00FE
		internal CustomNavBarPanelProperty(oo_0oooo0o A_0)
		{
			this.o.00__. = A_0;
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06004296 RID: 17046 RVA: 0x001C1F0D File Offset: 0x001C010D
		// (set) Token: 0x06004297 RID: 17047 RVA: 0x001C1F1A File Offset: 0x001C011A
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

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06004298 RID: 17048 RVA: 0x001C1F28 File Offset: 0x001C0128
		// (set) Token: 0x06004299 RID: 17049 RVA: 0x001C1F3A File Offset: 0x001C013A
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

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x0600429A RID: 17050 RVA: 0x001C1F4D File Offset: 0x001C014D
		// (set) Token: 0x0600429B RID: 17051 RVA: 0x001C1F5F File Offset: 0x001C015F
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

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x0600429C RID: 17052 RVA: 0x001C1F72 File Offset: 0x001C0172
		// (set) Token: 0x0600429D RID: 17053 RVA: 0x001C1F7F File Offset: 0x001C017F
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

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x0600429E RID: 17054 RVA: 0x001C1F8D File Offset: 0x001C018D
		// (set) Token: 0x0600429F RID: 17055 RVA: 0x001C1F9A File Offset: 0x001C019A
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

		// Token: 0x04001B4D RID: 6989
		private oo_0oooo0o <<EMPTY_NAME>>;
	}
}

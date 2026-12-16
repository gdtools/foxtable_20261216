using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200003C RID: 60
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class PropertyGridEx2 : PropertyGrid
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x00005460 File Offset: 0x00003660
		public PropertyGridEx2()
		{
			this._LabelWidth = 200;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00005474 File Offset: 0x00003674
		protected override void OnLayout(LayoutEventArgs e)
		{
			Control control = base.Controls[2];
			Type type = control.GetType();
			if (!base.DesignMode)
			{
				type.InvokeMember("MoveSplitterTo", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, control, new object[]
				{
					this.LabelWidth
				});
			}
			base.OnLayout(e);
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x000054CB File Offset: 0x000036CB
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x000054D3 File Offset: 0x000036D3
		public int LabelWidth
		{
			get
			{
				return this._LabelWidth;
			}
			set
			{
				this._LabelWidth = value;
			}
		}

		// Token: 0x0400018D RID: 397
		private int _LabelWidth;
	}
}

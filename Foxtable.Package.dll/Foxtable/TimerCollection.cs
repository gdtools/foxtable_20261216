using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x0200031C RID: 796
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0658")]
	public class TimerCollection : IEnumerable<Timer>
	{
		// Token: 0x06002B3C RID: 11068 RVA: 0x0012E920 File Offset: 0x0012CB20
		public TimerCollection()
		{
			this.o._Oo_0O0_ooO0. = new Dictionary<string, Timer>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06002B3D RID: 11069 RVA: 0x0012E938 File Offset: 0x0012CB38
		// (set) Token: 0x06002B3E RID: 11070 RVA: 0x0012E940 File Offset: 0x0012CB40
		public bool Pause
		{
			get
			{
				return this.o._Oo_0O0_ooO0.;
			}
			set
			{
				this.o._Oo_0O0_ooO0. = value;
			}
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x0012E94C File Offset: 0x0012CB4C
		public void Clear()
		{
			try
			{
				foreach (Timer timer in this.o._Oo_0O0_ooO0..Values)
				{
					timer.Enabled = false;
					timer.Dispose();
				}
			}
			finally
			{
				Dictionary<string, Timer>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			this.o._Oo_0O0_ooO0..Clear();
		}

		// Token: 0x06002B40 RID: 11072 RVA: 0x0012E9B4 File Offset: 0x0012CBB4
		public void Add(string key, Timer timer)
		{
			this.o._Oo_0O0_ooO0..Add(key, timer);
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x0012E9C3 File Offset: 0x0012CBC3
		public void Remove(string key)
		{
			this.o._Oo_0O0_ooO0..Remove(key);
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x0012E9D2 File Offset: 0x0012CBD2
		public IEnumerator<Timer> GetEnumerator()
		{
			return this.Values.GetEnumerator();
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x0012E9DF File Offset: 0x0012CBDF
		IEnumerator IEnumerable.<<EMPTY_NAME>>()
		{
			return this.Values.GetEnumerator();
		}

		// Token: 0x17000A3D RID: 2621
		public Timer this[string A_0]
		{
			get
			{
				return this.o._Oo_0O0_ooO0.[A_0];
			}
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06002B45 RID: 11077 RVA: 0x0012E9FA File Offset: 0x0012CBFA
		public int Count
		{
			get
			{
				return this.o._Oo_0O0_ooO0..Count;
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06002B46 RID: 11078 RVA: 0x0012EA07 File Offset: 0x0012CC07
		public IEnumerable<string> Keys
		{
			get
			{
				return this.o._Oo_0O0_ooO0..Keys;
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06002B47 RID: 11079 RVA: 0x0012EA14 File Offset: 0x0012CC14
		public IEnumerable<Timer> Values
		{
			get
			{
				return this.o._Oo_0O0_ooO0..Values;
			}
		}

		// Token: 0x04001190 RID: 4496
		private Dictionary<string, Timer> <<EMPTY_NAME>>;

		// Token: 0x04001191 RID: 4497
		private bool <<EMPTY_NAME>>;
	}
}

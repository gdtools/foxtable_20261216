using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000F7 RID: 247
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class AudioJs
	{
		// Token: 0x06000D58 RID: 3416 RVA: 0x0005F1BB File Offset: 0x0005D3BB
		public void Play(params object[] args)
		{
			if (args.Length == 1)
			{
				this.Play(Conversions.ToString(args[0]));
				return;
			}
			if (args.Length == 2)
			{
				this.Play(Conversions.ToString(args[0]), (AudioPlayMode)Conversions.ToInteger(args[1]));
			}
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0005F1EE File Offset: 0x0005D3EE
		public void Play(string file)
		{
			OO_00oOO.Audio.Play(file);
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x0005F1FB File Offset: 0x0005D3FB
		public void Play(string file, AudioPlayMode mode)
		{
			OO_00oOO.Audio.Play(file, mode);
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0005F209 File Offset: 0x0005D409
		public void Stop()
		{
			OO_00oOO.Audio.Stop();
		}
	}
}

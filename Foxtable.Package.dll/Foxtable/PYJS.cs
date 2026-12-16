using System;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000C4 RID: 196
	[ComVisible(true)]
	public class PYJS
	{
		// Token: 0x06000878 RID: 2168 RVA: 0x0003A03C File Offset: 0x0003823C
		public string GetPY(params object[] args)
		{
			string result;
			switch (args.Length)
			{
			case 1:
				result = PY.GetPY(Conversions.ToString(args[0]));
				break;
			case 2:
				result = PY.GetPY(Conversions.ToString(args[0]), Conversions.ToBoolean(args[1]));
				break;
			case 3:
				result = PY.GetPY(Conversions.ToString(args[0]), Conversions.ToBoolean(args[1]), Conversions.ToInteger(args[2]));
				break;
			default:
				result = null;
				break;
			}
			return result;
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0003A0B0 File Offset: 0x000382B0
		public string GetNamePY(params object[] args)
		{
			string result;
			switch (args.Length)
			{
			case 1:
				result = PY.GetNamePY(Conversions.ToString(args[0]));
				break;
			case 2:
				result = PY.GetNamePY(Conversions.ToString(args[0]), Conversions.ToBoolean(args[1]));
				break;
			case 3:
				result = PY.GetNamePY(Conversions.ToString(args[0]), Conversions.ToBoolean(args[1]), Conversions.ToInteger(args[2]));
				break;
			default:
				result = null;
				break;
			}
			return result;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0003A122 File Offset: 0x00038322
		public bool IsHanzi(string @char)
		{
			return PY.IsHanzi(@char[0]);
		}
	}
}

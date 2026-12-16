using System;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001E4 RID: 484
	internal class o00O_O
	{
		// Token: 0x0600183C RID: 6204 RVA: 0x000AC0B0 File Offset: 0x000AA2B0
		static o00O_O()
		{
			char[] array = "modnaR.metsyS".ToCharArray();
			Array.Reverse(array);
			o00O_O.oo0.0o0_0. = RuntimeHelpers.GetObjectValue(Activator.CreateInstance(Type.GetType(new string(array))));
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x000AC0E8 File Offset: 0x000AA2E8
		internal static int <<EMPTY_NAME>>()
		{
			return Conversions.ToInteger(NewLateBinding.LateGet(o00O_O.oo0.0o0_0., null, "Next", new object[0], null, null, null));
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x000AC108 File Offset: 0x000AA308
		internal static int <<EMPTY_NAME>>(int A_0, int A_1)
		{
			object[] array;
			bool[] array2;
			object value = NewLateBinding.LateGet(o00O_O.oo0.0o0_0., null, "Next", array = new object[]
			{
				A_0,
				A_1
			}, null, null, array2 = new bool[]
			{
				true,
				true
			});
			if (array2[0])
			{
				A_0 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
			}
			if (array2[1])
			{
				A_1 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
			}
			return Conversions.ToInteger(value);
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x000AC19C File Offset: 0x000AA39C
		internal static int <<EMPTY_NAME>>(int A_0)
		{
			object[] array;
			bool[] array2;
			object value = NewLateBinding.LateGet(o00O_O.oo0.0o0_0., null, "Next", array = new object[]
			{
				A_0
			}, null, null, array2 = new bool[]
			{
				true
			});
			if (array2[0])
			{
				A_0 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
			}
			return Conversions.ToInteger(value);
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x000AC200 File Offset: 0x000AA400
		internal static double <<EMPTY_NAME>>()
		{
			return Conversions.ToDouble(NewLateBinding.LateGet(o00O_O.oo0.0o0_0., null, "NextDouble", new object[0], null, null, null));
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x000AC220 File Offset: 0x000AA420
		internal static string <<EMPTY_NAME>>(int A_0)
		{
			if (A_0 > 32)
			{
				A_0 = 32;
			}
			if (A_0 < 1)
			{
				A_0 = 1;
			}
			return Guid.NewGuid().ToString().Replace("-", "").Substring(0, A_0);
		}

		// Token: 0x040009AC RID: 2476
		private static object <<EMPTY_NAME>>;
	}
}

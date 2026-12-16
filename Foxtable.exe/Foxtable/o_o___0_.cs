using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020001E0 RID: 480
	[DefaultMember("Item")]
	[ComVisible(true)]
	public class o_o___0_
	{
		// Token: 0x06001733 RID: 5939 RVA: 0x000A9601 File Offset: 0x000A7801
		public o_o___0_(Assembly A_0, string A_1)
		{
			this.O_.O0O0O. = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
			this.O_.O0O0O. = A_0;
			this.O_.O0O0O. = A_1;
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x000A9628 File Offset: 0x000A7828
		private Type <<EMPTY_NAME>>(string A_0)
		{
			Type result;
			if (this.O_.O0O0O..ContainsKey(A_0))
			{
				result = this.O_.O0O0O.[A_0];
			}
			else
			{
				A_0.ToLower();
				Type type = this.O_.O0O0O..GetType(this.O_.O0O0O. + "." + A_0, false, true);
				if (type != null)
				{
					this.O_.O0O0O..Add(A_0, type);
					result = type;
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x000A9694 File Offset: 0x000A7894
		public object <<EMPTY_NAME>>(string A_0)
		{
			Type type = this.O_.O0O0O.(A_0);
			object result;
			if (type != null)
			{
				if (type.IsClass || (type.IsValueType && !type.IsEnum && !type.IsPrimitive))
				{
					try
					{
						return Activator.CreateInstance(type);
					}
					catch (Exception ex)
					{
						return null;
					}
				}
				result = new DyncMemberAccessor(type);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x000A9704 File Offset: 0x000A7904
		public IEnumerator <<EMPTY_NAME>>()
		{
			return Enumerable.Empty<object>().GetEnumerator();
		}

		// Token: 0x0400099C RID: 2460
		private string <<EMPTY_NAME>>;

		// Token: 0x0400099D RID: 2461
		private readonly Assembly <<EMPTY_NAME>>;

		// Token: 0x0400099E RID: 2462
		private readonly Dictionary<string, Type> <<EMPTY_NAME>>;
	}
}

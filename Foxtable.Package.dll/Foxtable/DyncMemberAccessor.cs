using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020001D6 RID: 470
	[ComVisible(true)]
	public class DyncMemberAccessor
	{
		// Token: 0x060016EA RID: 5866 RVA: 0x00093C09 File Offset: 0x00091E09
		public DyncMemberAccessor(Type A_0)
		{
			this.oOO.0. = A_0;
		}

		// Token: 0x170004E6 RID: 1254
		public object this[string A_0]
		{
			get
			{
				object result;
				if (this.oOO.0..IsEnum)
				{
					result = Enum.Parse(this.oOO.0., A_0, true);
				}
				else
				{
					PropertyInfo property = this.oOO.0..GetProperty(A_0, BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public);
					if (property != null)
					{
						result = property.GetValue(null);
					}
					else
					{
						FieldInfo field = this.oOO.0..GetField(A_0, BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public);
						if (field != null)
						{
							result = field.GetValue(null);
						}
						else
						{
							result = null;
						}
					}
				}
				return result;
			}
		}

		// Token: 0x0400091D RID: 2333
		private readonly Type <<EMPTY_NAME>>;

		// Token: 0x0400091E RID: 2334
		private const BindingFlags <<EMPTY_NAME>> = BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public;
	}
}

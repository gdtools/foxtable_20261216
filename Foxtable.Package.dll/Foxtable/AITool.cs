using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001D9 RID: 473
	public class AITool
	{
		// Token: 0x060016F9 RID: 5881 RVA: 0x00094434 File Offset: 0x00092634
		public AITool()
		{
			this.Parameters = new List<AIParameter>();
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x060016FA RID: 5882 RVA: 0x00094447 File Offset: 0x00092647
		// (set) Token: 0x060016FB RID: 5883 RVA: 0x0009444F File Offset: 0x0009264F
		public string Name { get; set; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x060016FC RID: 5884 RVA: 0x00094458 File Offset: 0x00092658
		// (set) Token: 0x060016FD RID: 5885 RVA: 0x00094460 File Offset: 0x00092660
		public string Description { get; set; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x060016FE RID: 5886 RVA: 0x00094469 File Offset: 0x00092669
		// (set) Token: 0x060016FF RID: 5887 RVA: 0x00094471 File Offset: 0x00092671
		public List<AIParameter> Parameters { get; set; }

		// Token: 0x06001700 RID: 5888 RVA: 0x0009447C File Offset: 0x0009267C
		public AIParameter AddParameter(string name, string type, string description, bool isRequired = false, string arrayItemType = "string", IEnumerable<object> enumValues = null)
		{
			AIParameter aiparameter = new AIParameter
			{
				Name = name,
				Type = type,
				Description = description,
				IsRequired = isRequired,
				ArrayItemType = arrayItemType,
				EnumValues = enumValues
			};
			this.Parameters.Add(aiparameter);
			return aiparameter;
		}

		// Token: 0x04000921 RID: 2337
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000922 RID: 2338
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000923 RID: 2339
		[CompilerGenerated]
		private List<AIParameter> <<EMPTY_NAME>>;
	}
}

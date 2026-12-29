using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace QoLPHOENIXf20
{
	public class QoLPHOENIXf20Config : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		[DefaultValue(true)]
		public bool TerraprismaBagDrop;
	}
}

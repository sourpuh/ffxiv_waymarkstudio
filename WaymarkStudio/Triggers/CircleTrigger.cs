using Dalamud.Game.ClientState.Objects.SubKinds;
using Newtonsoft.Json;
using Pictomancy;
using System;
using System.Linq;
using System.Numerics;

namespace WaymarkStudio.Triggers;
public class CircleTrigger
{
    public string Name;
    public ushort TerritoryId;
    public Vector3 Center;
    public float Radius;
    [JsonIgnore] public bool Editing;

    [JsonConstructor]
    public CircleTrigger(string Name, ushort TerritoryId)
    {
        this.Name = Name;
        this.TerritoryId = TerritoryId;
        Radius = 5;
    }

    public CircleTrigger(CircleTrigger other) : this(other.Name, other.TerritoryId)
    {
        CopyFrom(other);
    }

    public void CopyFrom(CircleTrigger other)
    {
        Name = other.Name;
        TerritoryId = other.TerritoryId;
        Center = other.Center;
        Radius = other.Radius;
    }

    private static readonly PctDxParams projection = new() { ProjectionHeight = 5 };

    public void Draw(bool highlight = false)
    {
        if (!Plugin.Overlay.CanDraw)
            return;

        var alphaScale = 1f;
        if (highlight || Editing)
        {
            var pulse = (Environment.TickCount64 % 2000) / 1000f;
            if (pulse > 1) pulse = 2f - pulse;
            alphaScale = 0.25f + 0.75f * pulse;
        }
        byte A(int alpha) => (byte)(alpha * alphaScale);

        Plugin.Overlay.list.Add((PctDrawList drawList) =>
            {
                int numSegments = Math.Max(2, (int)(Radius / 2.5)) * 8;

                float angleStep = MathF.PI * 2 / numSegments;

                var radius1 = MathF.Max(0, Radius - 1);
                var radius2 = MathF.Max(0, Radius - 2);
                var radius3 = MathF.Max(0, Radius - 3);

                var white0 = 0xFFFFFFFF;
                var black0 = 0xFF000000;
                for (int step = 0; step < numSegments; step++)
                {
                    uint color0 = step % 2 == 0 ? white0 : black0;
                    uint color1 = step % 2 == 0 ? black0 : white0;

                    drawList.AddFanFilled(Center, radius1, Radius, step * angleStep, (step + 1) * angleStep, color0.WithAlpha(A(125)), color0.WithAlpha(A(150)), p: projection);
                    drawList.AddFanFilled(Center, radius2, radius1, step * angleStep, (step + 1) * angleStep, color1.WithAlpha(A(100)), color1.WithAlpha(A(125)), p: projection);
                    drawList.AddFanFilled(Center, radius3, radius2, step * angleStep, (step + 1) * angleStep, color0.WithAlpha(A(75)), color0.WithAlpha(A(100)), p: projection);
                }
                uint color = (Contains(Plugin.ObjectTable.LocalPlayer) ? 0xFFFFFFFF : 0xFF000000).WithAlpha(0xFF);
                drawList.AddFanFilled(Center, MathF.Max(0, Radius - 0.025f), Radius + 0.025f, 0, MathF.PI * 2, color, p: projection);
            });
    }

    public bool Contains(IPlayerCharacter? character)
    {
        if (character == null) return false;
        return Contains(character.Position);
    }

    public bool Contains(Vector3 point)
    {
        return Vector2.DistanceSquared(point.XZ, Center.XZ) < Radius * Radius;
    }

    internal bool IsCompatibleTerritory(ushort territoryId)
    {
        return TerritorySheet.GetAlternativeIds(TerritoryId).Contains(territoryId);
    }
}

using System.Collections.Generic;

namespace DellarteDellaGuerra.Domain.Diplomacy.Port
{
    public interface IConstantWarRepository
    {
        IReadOnlyList<ConstantWar> LoadConstantWars();
    }
}

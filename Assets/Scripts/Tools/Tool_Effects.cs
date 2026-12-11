public class Tool_Effects
{
    public void HandlePrimaryClick(
        Tile tile,
        InputState state,
        int amount)
    {
        if (tile == null)
        {
            return;
        }

        Character_World character_World = tile.World_Entity as Character_World;

        if (character_World == null)
            return;

        switch (state)
        {
            case InputState.Default:
                character_World.Damage(amount);
                break;
            case InputState.Armor:
                character_World.ApplyArmor();
                break;
            case InputState.Barrier:
                character_World.ApplyBarrier();
                break;
            case InputState.Bleed:
                character_World.ApplyBleed();
                break;
            case InputState.Blinded:
                character_World.ApplyBlinded();
                break;
            case InputState.Burn:
                character_World.ApplyBurn();
                break;
            case InputState.Reload:
                character_World.ApplyReloading();
                break;
            case InputState.Root:
                character_World.ApplyRooted();
                break;
            case InputState.Slowed:
                character_World.ApplySlowed();
                break;
            case InputState.Stun:
                character_World.ApplyStunned();
                break;
            case InputState.Venom:
                character_World.ApplyVenom();
                break;
            case InputState.TrueDamage:
                character_World.Damage(amount, true, true);
                break;
            case InputState.SpellPierce:
                character_World.Damage(amount, true, false);
                break;
            case InputState.ArmorPierce:
                character_World.Damage(amount, false, true);
                break;
            case InputState.Restoration:
                character_World.ApplyRestoration();
                break;
            default:
                break;
        }
    }

    public void HandleAlternateClick(
        Tile tile,
        InputState state,
        int amount)
    {
        if (tile == null)
        {
            return;
        }

        Character_World character_World = tile.World_Entity as Character_World;

        if (character_World == null)
            return;

        switch (state)
        {
            case InputState.Default:
                character_World.Heal(amount);
                break;
            case InputState.Bleed:
                character_World.CleanseBleed();
                break;
            case InputState.Blinded:
                character_World.CleanseBlinded();
                break;
            case InputState.Burn:
                character_World.CleanseBurn();
                break;
            case InputState.Reload:
                character_World.CleanseReload();
                break;
            case InputState.Root:
                character_World.CleanseRoot();
                break;
            case InputState.Slowed:
                character_World.CleanseSlowed();
                break;
            case InputState.Stun:
                character_World.CleanseStunned();
                break;
            case InputState.Venom:
                character_World.CleanseVenom();
                break;
            case InputState.Restoration:
                character_World.CleanseRestoration();
                break;
            default:
                break;
        }
    }
}

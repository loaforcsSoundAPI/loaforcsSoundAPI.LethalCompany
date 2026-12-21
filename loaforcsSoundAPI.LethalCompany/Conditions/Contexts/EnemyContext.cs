using loaforcsSoundAPI.SoundPacks.Data.Conditions;
using UnityEngine;

namespace loaforcsSoundAPI.LethalCompany.Conditions.Contexts;

public class EnemyContext(AudioSource source, EnemyAI enemy) : IContext {
    public AudioSource Source => source;
    public EnemyAI Enemy => enemy;
    public EnemyType EnemyType => enemy ? enemy.enemyType : null;
}
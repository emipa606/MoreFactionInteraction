using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MoreFactionInteraction;

public class EventDef : Def
{
    private readonly Type workerClass = typeof(EventRewardWorker);

    public readonly float xPGainFirstLoser = 2000f;
    public readonly float xPGainFirstOther = 1000f;

    public readonly float xPGainFirstPlace = 4000f;
    public List<SkillDef> learnedSkills;

    [MustTranslate] public string outComeFirstOther;

    [MustTranslate] public string outComeFirstPlace;

    [MustTranslate] public string outcomeFirstLoser;

    public StatDef relevantStat;
    public ThingSetMakerDef rewardFirstLoser;
    public ThingSetMakerDef rewardFirstOther;
    public ThingSetMakerDef rewardFirstPlace;

    [MustTranslate] public string theme;

    [MustTranslate] public string themeDesc;

    //don't know why vanilla caches it but there's prolly good reason for it.
    [field: Unsaved]
    public EventRewardWorker Worker
    {
        get
        {
            field ??= (EventRewardWorker)Activator.CreateInstance(workerClass);

            return field;
        }
    }
}
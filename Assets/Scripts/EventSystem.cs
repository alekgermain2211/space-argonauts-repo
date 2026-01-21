using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum EEvents
{
    ON_DECREASED_HEALTH,
    ON_INCREASED_POINTS,
    ON_BOMB_ADDED_TO_INVENTORY,
    ON_BOMB_REMOVED_FROM_INVENTORY,
    ON_BOMB_EXPLOSION,
    ON_DEATH,
    ON_DEMO_END,
    ON_DISABLING_COLLIDER,
    ON_ENEMY_ATTACHED_TO_CAMERA,
    ON_ENEMY_DETACHED_FROM_CAMERA,
    ON_ENEMY_HIT,
    ON_FIGHTERS_SPAWN,
    ON_SAVING_SCORE,
    ON_LOADING_SCORE,
    ON_FINAL_SCORE,
    ON_GOLEM_EVENT,
    ON_FALLING_RUINS_EVENT,
    ON_LEVEL_END,
    ON_LEVEL_TWO_END,
    ON_CUTSCENE_START,
    ON_METEOR_EVENT,
    ON_RETRY_LEVEL,
    ON_SHOW_END_TEXT
}

public class EventSystem : MonoBehaviour
{
    private static EventSystem instance;

    private Dictionary<EEvents, Action<Dictionary<string, object>>> events;

    private EventSystem()
    {
        events = new Dictionary<EEvents, Action<Dictionary<string, object>>>();
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static EventSystem GetInstance()
    {
        return instance;
    }

    public void SubscribeTo(EEvents eventId, Action<Dictionary<string, object>> function)
    {
        if (events.ContainsKey(eventId))
        {
            events[eventId] += function;
        }
        else
        {
            events.Add(eventId, function);
        }
    }

    public void UnsubscribeTo(EEvents eventId, Action<Dictionary<string, object>> function)
    {
        if (events.ContainsKey(eventId))
        {
            events[eventId] -= function;
        }
    }

    public void TriggerEvent(EEvents eventId, Dictionary<string, object> parameters)
    {
        if (events.ContainsKey(eventId))
        {
            events[eventId].Invoke(parameters);
        }
    }
}

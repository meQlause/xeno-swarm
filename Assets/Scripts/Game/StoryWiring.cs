using ALS.Core;

namespace ALS.Game
{
    public class StoryWiring
    {
        private readonly StoryKit _kit;
        private readonly RunFlow _flow;
        private readonly SessionServices _services;
        private readonly GameStateMachine _states;

        public StoryWiring(StoryKit kit, RunFlow flow, SessionServices services, GameStateMachine states)
        {
            _kit = kit;
            _flow = flow;
            _services = services;
            _states = states;
        }

        public void Bind(SkillScene scene, SkillWorld world, SkillOutputs outputs)
        {
            _flow.BindStory(world.Chapter, world.Scale);
            _kit.Bind(world.Chapter, _services, _states, scene.Health);
            _kit.BindWorld(scene, world, outputs);
        }
    }
}

using System;

namespace MMO_RPG
{
    internal abstract class Handler
    {

        private Handler next;

        public Handler SetNext(Handler handler)
        {
            next = handler;
            return handler;
        }

        public abstract ICommand Handle(string input);

        protected ICommand PassToNext(string input)
        {
            if (next != null)
            {
                return next.Handle(input);
            }
            throw new ArgumentException("Unknown command: " + input);
        }


    }
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;

namespace Helicopter.Core
{
	public class InputState
	{
		private GamePadState prevInput;

		private GamePadState currInput;

		// all GamePad Input States
		private GamePadState[] allGamepadInputs = new GamePadState[4];
		private GamePadState[] allPrevGamepadInputs = new GamePadState[4];

        private KeyboardState prevKeyInput;

		private KeyboardState currKeyInput;

        private TouchCollection prevTouches;

        private TouchCollection currTouches;

		private int indexFromPlayerIndex(PlayerIndex pi)
		{
			switch (pi) {
				case PlayerIndex.One:
					return 0;
                case PlayerIndex.Two:
                    return 1;
                case PlayerIndex.Three:
                    return 2;
                case PlayerIndex.Four:
                    return 3;

            }
			return -1;
		}

		public void Update()
		{
			for (PlayerIndex playerIndex = PlayerIndex.One; playerIndex <= PlayerIndex.Four; playerIndex++)
			{
				allGamepadInputs[indexFromPlayerIndex(playerIndex)] = GamePad.GetState(playerIndex);
			}

            if (Global.playerIndex.HasValue)
			{
				this.currInput = allGamepadInputs[indexFromPlayerIndex(Global.playerIndex.Value)];
			}
			this.currKeyInput = Keyboard.GetState();
            this.currTouches = TouchPanel.GetState();
        }

		public void EndUpdate()
		{
			for (int i = 0; i < allGamepadInputs.Length; i++)
			{
				this.allPrevGamepadInputs[i] = allGamepadInputs[i];
			}

			this.prevInput = this.currInput;
			this.prevKeyInput = this.currKeyInput;
            this.prevTouches = this.currTouches;
        }

        public bool IsThingTouched()
        {
            bool flag = this.currTouches.Count > 0 && this.prevTouches.Count == 0;
            bool flag2 = false;
            return flag || flag2;
        }

        public bool IsButtonPressed(Buttons button, PlayerIndex? playerIndex = null)
		{
			GamePadState state = this.currInput;
			if (playerIndex.HasValue)
			{
				state = allGamepadInputs[indexFromPlayerIndex(playerIndex.Value)];
			}

            GamePadState prevState = this.prevInput;
            if (playerIndex.HasValue)
            {
                prevState = allPrevGamepadInputs[indexFromPlayerIndex(playerIndex.Value)];
            }

            bool flag = state.IsButtonDown(button) && prevState.IsButtonUp(button);
			bool flag2 = false;
			switch (button)
			{
			case Buttons.A:
				flag2 = this.currKeyInput.IsKeyDown(Keys.Space) && this.prevKeyInput.IsKeyUp(Keys.Space);
				break;
			case Buttons.B:
				flag2 = this.currKeyInput.IsKeyDown(Keys.B) && this.prevKeyInput.IsKeyUp(Keys.B);
				break;
			case Buttons.DPadLeft:
				flag = flag || (state.ThumbSticks.Left.X < -0.5f && prevState.ThumbSticks.Left.X >= -0.5f);
				flag2 = this.currKeyInput.IsKeyDown(Keys.Left) && this.prevKeyInput.IsKeyUp(Keys.Left);
				break;
			case Buttons.DPadRight:
				flag = flag || (state.ThumbSticks.Left.X > 0.5f && prevState.ThumbSticks.Left.X <= 0.5f);
				flag2 = this.currKeyInput.IsKeyDown(Keys.Right) && this.prevKeyInput.IsKeyUp(Keys.Right);
				break;
			case Buttons.DPadUp:
				flag = flag || (state.ThumbSticks.Left.Y > 0.5f && prevState.ThumbSticks.Left.Y <= 0.5f);
				flag2 = this.currKeyInput.IsKeyDown(Keys.Up) && this.prevKeyInput.IsKeyUp(Keys.Up);
				break;
			case Buttons.DPadDown:
				flag = flag || (state.ThumbSticks.Left.Y < -0.5f && prevState.ThumbSticks.Left.Y >= -0.5f);
				flag2 = this.currKeyInput.IsKeyDown(Keys.Down) && this.prevKeyInput.IsKeyUp(Keys.Down);
				break;
			case Buttons.Start:
				flag2 = this.currKeyInput.IsKeyDown(Keys.S) && this.prevKeyInput.IsKeyUp(Keys.S);
				break;
			case Buttons.BigButton:
				flag2 = this.currKeyInput.IsKeyDown(Keys.F1) && this.prevKeyInput.IsKeyUp(Keys.F1);
				break;
			}
			return flag || flag2;
		}

		public bool IsButtonUp(Buttons button, PlayerIndex? playerIndex = null)
        {
            GamePadState state = this.currInput;
            if (playerIndex.HasValue)
            {
                state = allGamepadInputs[indexFromPlayerIndex(playerIndex.Value)];
            }
            bool flag = state.IsButtonUp(button);
			bool flag2 = false;
			switch (button)
			{
			case Buttons.A:
				flag2 = this.currKeyInput.IsKeyUp(Keys.Space);
				break;
			case Buttons.B:
				flag2 = this.currKeyInput.IsKeyUp(Keys.B);
				break;
			case Buttons.DPadLeft:
				flag2 = this.currKeyInput.IsKeyUp(Keys.Left);
				break;
			case Buttons.DPadRight:
				flag2 = this.currKeyInput.IsKeyUp(Keys.Right);
				break;
			case Buttons.DPadUp:
				flag2 = this.currKeyInput.IsKeyUp(Keys.Up);
				break;
			case Buttons.DPadDown:
				flag2 = this.currKeyInput.IsKeyUp(Keys.Down);
				break;
			case Buttons.Start:
				flag2 = this.currKeyInput.IsKeyUp(Keys.S);
				break;
            case Buttons.BigButton:
                flag2 = this.currKeyInput.IsKeyUp(Keys.F1);
                break;
            }
			return flag || flag2;
		}

		public bool IsButtonDown(Buttons button, PlayerIndex? playerIndex = null)
        {
            GamePadState state = this.currInput;
            if (playerIndex.HasValue)
            {
                state = allGamepadInputs[indexFromPlayerIndex(playerIndex.Value)];
            }
            bool flag = state.IsButtonDown(button);
			bool flag2 = false;
			switch (button)
			{
			case Buttons.A:
				flag2 = this.currKeyInput.IsKeyDown(Keys.Space);
				break;
			case Buttons.B:
				flag2 = this.currKeyInput.IsKeyDown(Keys.B);
				break;
			case Buttons.DPadLeft:
				flag2 = this.currKeyInput.IsKeyDown(Keys.Left);
				break;
			case Buttons.DPadRight:
				flag2 = this.currKeyInput.IsKeyDown(Keys.Right);
				break;
			case Buttons.DPadUp:
				flag2 = this.currKeyInput.IsKeyDown(Keys.Up);
				break;
			case Buttons.DPadDown:
				flag2 = this.currKeyInput.IsKeyDown(Keys.Down);
				break;
			case Buttons.Start:
				flag2 = this.currKeyInput.IsKeyDown(Keys.S);
				break;
            case Buttons.BigButton:
                flag2 = this.currKeyInput.IsKeyDown(Keys.F1);
                break;
            }
			return flag || flag2;
		}
	}
}

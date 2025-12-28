using System.Collections;
using System.Collections.Generic;
using Codebase.Core.Domain;
using Codebase.Core.Execution;
using Codebase.Features.GameObjectsRuntime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Codebase.Features.Demo
{
    public class DemoBootstrapper : MonoBehaviour
    {
        [Header("Scene refs")]
        public RuntimeObjectController cat1;
        public TMP_InputField codeInput;
        public TMP_Text errorText;
        public Button runButton;
        public Button resetButton;

        Coroutine _runRoutine;

        void Start()
        {
            // Default demo program
            if (string.IsNullOrWhiteSpace(codeInput.text))
            {
                codeInput.text =
@"cat1.moveSteps(2);
cat1.turnLeft(90);
cat1.moveSteps(2);";
            }

            runButton.onClick.AddListener(OnRun);
            resetButton.onClick.AddListener(OnReset);

            errorText.text = "";
        }

        void OnRun()
        {
            errorText.text = "";

            if (!SimpleCompiler.TryCompile(codeInput.text, out var program, out var errors))
            {
                errorText.text = string.Join("\n", errors);
                return;
            }

            // Stop previous run
            if (_runRoutine != null) StopCoroutine(_runRoutine);
            cat1.StopAll();

            _runRoutine = StartCoroutine(RunProgram(program));
        }

        void OnReset()
        {
            errorText.text = "";
            if (_runRoutine != null) StopCoroutine(_runRoutine);
            _runRoutine = null;
            cat1.ResetPose();
        }

        IEnumerator RunProgram(List<Instruction> program)
        {
            foreach (var inst in program)
            {
                // Only cat1 supported for this demo slice
                if (inst.TargetName != "cat1")
                {
                    errorText.text = $"Runtime error: Unknown object '{inst.TargetName}'.";
                    yield break;
                }

                switch (inst.Op)
                {
                    case OpCode.MoveSteps:
                        yield return cat1.MoveSteps(inst.Value);
                        break;
                    case OpCode.TurnLeft:
                        yield return cat1.TurnDegrees(inst.Value);
                        break;
                    case OpCode.TurnRight:
                        yield return cat1.TurnDegrees(-inst.Value);
                        break;
                }
            }
        }
    }
}

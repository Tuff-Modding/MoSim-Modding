using System.Collections;
using Games.Reefscape.Enums;
using Games.Reefscape.GamePieceSystem;
using Games.Reefscape.Robots;
using MoSimCore.BaseClasses.GameManagement;
using MoSimCore.Enums;
using MoSimLib;
using RobotFramework.Components;
using RobotFramework.Controllers.GamePieceSystem;
using RobotFramework.Controllers.PidSystems;
using RobotFramework.Enums;
using RobotFramework.GamePieceSystem;
using UnityEngine;

namespace Prefabs.Reefscape.Robots.Mods._4481.Remb
{
    public class Rembrantv1 : ReefscapeRobotBase
    {

        [SerializeField] private GenericElevator elevator;
        [SerializeField] private GenericJoint arm;
        [SerializeField] private GenericJoint climbTop;
        [SerializeField] private GenericJoint climbBottom;
        [SerializeField] private GenericAnimationJoint climbBend1;
        [SerializeField] private GenericAnimationJoint climbBend2;
        // [SerializeField] private GenericJoint climbArm;
        // [SerializeField] private GenericJoint climbWrist;
        // [SerializeField] private GenericJoint droppyThing;
        // [SerializeField] private RembrandtClimber climbHitboxes;

        [Header("Pids")]
        [SerializeField] private PidConstants armPid;
        [SerializeField] private PidConstants elevatorPid;
        [SerializeField] private PidConstants climbTopPid;
        [SerializeField] private PidConstants climbBottomPid;
        // [SerializeField] private PidConstants climbArmPid;
        // [SerializeField] private PidConstants climbWristPid;
        // [SerializeField] private PidConstants droppyThingPid;

        [Header("Setpoints")]
        [SerializeField] private Rembrantsetpointv1 stow;

        [SerializeField] private Rembrantsetpointv1 intake;
        [SerializeField] private Rembrantsetpointv1 l1;
        [SerializeField] private Rembrantsetpointv1 l2;
        [SerializeField] private Rembrantsetpointv1 l3;
        [SerializeField] private Rembrantsetpointv1 l4;
        [SerializeField] private Rembrantsetpointv1 lowAlgae;
        [SerializeField] private Rembrantsetpointv1 highAlgae;
        [SerializeField] private Rembrantsetpointv1 bargePrep;
        [SerializeField] private Rembrantsetpointv1 bargePlace;
        [SerializeField] private Rembrantsetpointv1 groundAlgae;
        [SerializeField] private Rembrantsetpointv1 lollipop;
        [SerializeField] private Rembrantsetpointv1 climb;
        [SerializeField] private Rembrantsetpointv1 climbed;
        [SerializeField] private Rembrantsetpointv1 climbRetract1;
        [SerializeField] private Rembrantsetpointv1 climbRetract2;

        // [Header("Intakes")]
        [SerializeField] private ReefscapeGamePieceIntake coralIntake;
        [SerializeField] private ReefscapeGamePieceIntake algaeIntake;
        // [SerializeField] private ReefscapeGamePieceIntake algaeIntake;

        [Header("Game Piece States")]
        [SerializeField] private GamePieceState coralStowState;
        [SerializeField] private GamePieceState algaeStowState;
        [SerializeField] private Collider[] EEcolliders;


        [Header("Barge Algae Variables")]
        [SerializeField] private float vertical;
        [SerializeField] private float horizontal;
        [SerializeField] private float bargeDelay;
        // [SerializeField] private GamePieceState coralL4State;
        // [SerializeField] private GamePieceState algaeStowState;
        // [SerializeField] private GenericAnimationJoint[] algaeRollers;
        // [SerializeField] private GenericAnimationJoint[] topCoralRollers;
        // [SerializeField] private GenericAnimationJoint[] bottomCoralRollers;
        // [SerializeField] private GenericRoller[] rollers;
        // [SerializeField] private Collider[] EEcolliders;

        [Header("Audio")]
        // [SerializeField] private AudioSource algaeStallSource;
        // [SerializeField] private AudioClip algaeStallAudio;
        // [SerializeField] private AudioSource algaeRollerSource;
        // [SerializeField] private AudioClip algaeRollerAudio;
        // [SerializeField] private AudioSource coralRollerSource;
        // [SerializeField] private AudioClip coralRollerAudio;
        private float _algaeRollerTargetSpeed;
        private float _coralRollerTargetSpeed;

        private bool algaePlaced = false;
        private bool retractingClimb = false;
        private bool climbing = false;
        private RobotGamePieceController<ReefscapeGamePiece, ReefscapeGamePieceData>.GamePieceControllerNode _coralController;
        private RobotGamePieceController<ReefscapeGamePiece, ReefscapeGamePieceData>.GamePieceControllerNode _algaeController;




        private float _elevatorTargetHeight;
        private float _armTargetAngle;
        private float _climbTopTargetAngle;
        private float _climbBottomTargetAngle;
        private string intakeSetpoint;
        private bool _alreadyPlaced = false;
        private bool algaeSpinning = false;

        private bool hasClimbed = false;

        protected override void Start()
        {


            base.Start();
            _elevatorTargetHeight = 0;
            _armTargetAngle = 0;
            arm.SetPid(armPid);

            _climbTopTargetAngle = -100;
            climbTop.SetPid(climbTopPid);
            _climbBottomTargetAngle = -67;
            climbBottom.SetPid(climbBottomPid);
            RobotGamePieceController.SetPreload(coralStowState);
            _coralController = RobotGamePieceController.GetPieceByName(ReefscapeGamePieceType.Coral.ToString());
            _algaeController = RobotGamePieceController.GetPieceByName(ReefscapeGamePieceType.Algae.ToString());
            _coralController.gamePieceStates = new[]
            {
                coralStowState
            };
            _coralController.intakes.Add(coralIntake);
            _algaeController.intakes.Add(algaeIntake);

            _algaeController.gamePieceStates = new[]
            {
                algaeStowState
            };
        }


        private void SetSetpoint(Rembrantsetpointv1 setpoint)
        {
            if (!hasClimbed)
            {
                if (CurrentSetpoint == ReefscapeSetpoints.Climbed || CurrentSetpoint == ReefscapeSetpoints.Climb)
                {
                    _climbTopTargetAngle = setpoint.climbTopAngle;
                    if (Utils.InAngularRange(climbTop.GetSingleAxisAngle(JointAxis.X), -83, 1f))
                    {
                        _climbBottomTargetAngle = setpoint.climbBottomAngle;
                    }
                }

                _elevatorTargetHeight = setpoint.elevatorHeight;
                _armTargetAngle = setpoint.armAngle;
            }
            if (CurrentSetpoint == ReefscapeSetpoints.Climbed)
            {
                hasClimbed = true;
            }
        }

        private void UpdateSetpoints()
        {
            climbTop.SetTargetAngle(_climbTopTargetAngle).withAxis(JointAxis.X);
            climbBottom.SetTargetAngle(_climbBottomTargetAngle).withAxis(JointAxis.X);
            elevator.SetTarget(_elevatorTargetHeight);
            arm.SetTargetAngle(_armTargetAngle).withAxis(JointAxis.X);
        }
        private void FixedUpdate()
        {
            _coralController.SetTargetState(coralStowState);
            _algaeController.SetTargetState(algaeStowState);
            switch (CurrentSetpoint)
            {
                case ReefscapeSetpoints.Stow:
                    SetSetpoint(stow);
                    break;
                case ReefscapeSetpoints.Intake:
                    IntakePiece();
                    _coralController.RequestIntake(coralIntake, true);
                    break;
                case ReefscapeSetpoints.Place:
                    if (LastSetpoint == ReefscapeSetpoints.Barge)
                        {
                            StartCoroutine(ScoreBargeAlgae());

                            break;
                        }
                    PlacePiece();
                    break;
                case ReefscapeSetpoints.L1:
                    SetSetpoint(l1);
                    break;
                case ReefscapeSetpoints.Stack:
                    break;
                case ReefscapeSetpoints.L2:
                    SetSetpoint(l2);
                    break;
                case ReefscapeSetpoints.LowAlgae:
                    SetSetpoint(lowAlgae);
                        _algaeController.RequestIntake(algaeIntake, IntakeAction.IsPressed());
                    break;
                case ReefscapeSetpoints.L3:
                    SetSetpoint(l3);
                    break;
                case ReefscapeSetpoints.HighAlgae:
                    SetSetpoint(highAlgae);
                        _algaeController.RequestIntake(algaeIntake, IntakeAction.IsPressed());
                    break;
                case ReefscapeSetpoints.L4:
                    SetSetpoint(l4);
                    break;
                case ReefscapeSetpoints.Processor:
                    break;
                case ReefscapeSetpoints.Barge:
                    SetSetpoint(bargePrep);
                    break;
                case ReefscapeSetpoints.RobotSpecial:
                    break;
                case ReefscapeSetpoints.Climb:
                    SetSetpoint(climb);
                    break;
                case ReefscapeSetpoints.Climbed:
                    SetSetpoint(climbed);
                    break;
            }
            UpdateSetpoints();

            climbBend1.springAxis = JointAxis.Z;
            climbBend2.springAxis = JointAxis.Z;
            climbBend1.allowedDirection = -1;
            climbBend2.allowedDirection = 1;
            climbBend1.allowedVelocity = 100;
            climbBend2.allowedVelocity = 100;
            climbBend1.SpringLoaded();
            climbBend2.SpringLoaded();
        }






        private void PlacePiece()
        {
            if (CurrentRobotMode == ReefscapeRobotMode.Coral) {
                if (_coralController.HasPiece())
                {
                    _coralController.ReleaseGamePieceWithForce(new Vector3(0, 0, 5));
                }
            } else if (CurrentRobotMode == ReefscapeRobotMode.Algae)
            {
                if (_algaeController.HasPiece())
                {

                    if (LastSetpoint == ReefscapeSetpoints.Barge)
                    {
                        _coralController.ReleaseGamePieceWithContinuedForce(new Vector3(0, 0, 7), 0.15f, 0.9f);
                        _algaeController.ReleaseGamePieceWithForce(new Vector3(0, horizontal, vertical));

                    }
                    else
                    {
                        _algaeController.ReleaseGamePieceWithForce(new Vector3(0, 0, 5));
                    }
                }
            }
        }
        
        public IEnumerator ScoreBargeAlgae()
        {
            if (!algaePlaced)
            {
                SetSetpoint(bargePlace);
                foreach (var col in EEcolliders)
                {
                    col.enabled = false;
                }

                yield return new WaitForSeconds(bargeDelay);

                PlacePiece();

                yield return new WaitForSeconds(0.3f);
                foreach (var col in EEcolliders)
                {
                    col.enabled = true;
                }

            }
        }

        private void IntakePiece()
        {
            // if (CurrentRobotMode == ReefscapeRobotMode.Coral)
            // {
            //     SetSetpoint(intake);
            // }
                _coralController.RequestIntake(coralIntake, true);
                _coralController.SetTargetState(coralStowState);
                _algaeController.RequestIntake(algaeIntake, true);
                _algaeController.SetTargetState(algaeStowState);
        }
    }
}
namespace Wrapper
{
    using Kompas6API5;
    using Kompas6Constants3D;
    using Model;

    /// <summary>
    /// Выполняет пошаговое построение 3D-модели компьютерной
    /// аудиоколонки в системе КОМПАС-3D.
    /// </summary>
    public class AudioSpeakerBuilder
    {
        //TODO: XML-comments
        private readonly KompasWrapper _wrapper;

        /// <summary>
        /// Инициализирует новый экземпляр класса
        /// <see cref="AudioSpeakerBuilder"/> и создаёт обёртку API.
        /// </summary>
        public AudioSpeakerBuilder()
        {
            _wrapper = new KompasWrapper();
        }

        /// <summary>
        /// Проверяет ограничения параметров, запускает КОМПАС-3D и строит
        /// корпус, скругления, внутреннюю полость, отверстия и ножки.
        /// </summary>
        /// <param name="parameters">Параметры аудиоколонки.</param>
        public void Build(SpeakerParameters parameters)
        {
            parameters.CheckDependentParametersValue();

            _wrapper.OpenCAD();
            _wrapper.CreateDocument3D();

            BuildMainBox(
                parameters.Width,
                parameters.Height,
                parameters.Depth);

            if (parameters.IsFilletEnabled)
            {
                _wrapper.FilletExternalEdges(parameters.FilletRadius);
            }

            ApplyShellOperation(
                parameters.Width,
                parameters.Height,
                parameters.Depth,
                parameters.WallThickness);
            CutSpeakerHoles(parameters);

            if (parameters.IsLegsEnabled)
            {
                BuildLegs(
                    parameters.Width,
                    parameters.Depth,
                    parameters.LegHeight);
            }
        }

        private void BuildMainBox(double w, double h, double d)
        {
            ksEntity sketchEntity = _wrapper.CreateSketch(
                (short)Obj3dType.o3d_planeXOY);
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)sketchEntity.GetDefinition();
            ksDocument2D doc2D = (ksDocument2D)sketchDef.BeginEdit();
            _wrapper.CreateRectangle(doc2D, 0.0, 0.0, w, h);
            sketchDef.EndEdit();

            _wrapper.ExtrudeFace(sketchEntity, d);
        }

        //TODO: XML-comments
        private void ApplyShellOperation(
            double w,
            double h,
            double d,
            double t)
        {
            ksEntity sketchEntity = _wrapper.CreateOffsetSketch(
                (short)Obj3dType.o3d_planeXOY,
                t);
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)sketchEntity.GetDefinition();
            ksDocument2D doc2D = (ksDocument2D)sketchDef.BeginEdit();
            _wrapper.CreateRectangle(doc2D, t, t, w - t, h - t);
            sketchDef.EndEdit();

            _wrapper.CutExtrudeNormal(sketchEntity, d - (2.0 * t));
        }

        private void CutSpeakerHoles(SpeakerParameters parameters)
        {
            double centerX = parameters.Width / 2.0;
            double lowerRadius = parameters.LowerDiameter / 2.0;
            double upperRadius = parameters.UpperDiameter / 2.0;

            double lowerCenterY = SpeakerParameters.OffsetN1 + lowerRadius;
            double upperCenterY =
                SpeakerParameters.OffsetN1
                + parameters.LowerDiameter
                + SpeakerParameters.Gap
                + upperRadius;

            ksEntity sketchEntity = _wrapper.CreateSketch(
                (short)Obj3dType.o3d_planeXOY);
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)sketchEntity.GetDefinition();
            ksDocument2D doc2D = (ksDocument2D)sketchDef.BeginEdit();
            _wrapper.CreateCircle(
                doc2D,
                centerX,
                lowerCenterY,
                lowerRadius);
            _wrapper.CreateCircle(
                doc2D,
                centerX,
                upperCenterY,
                upperRadius);
            sketchDef.EndEdit();

            _wrapper.CutExtrudeFace(
                sketchEntity,
                parameters.WallThickness + 1.0);
        }

        private void BuildLegs(double w, double d, double legHeight)
        {
            const double legRadius = 8.0;
            const double edgeMargin = 20.0;

            ksEntity sketchEntity = _wrapper.CreateSketch(
                (short)Obj3dType.o3d_planeXOZ);
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)sketchEntity.GetDefinition();
            ksDocument2D doc2D = (ksDocument2D)sketchDef.BeginEdit();

            _wrapper.CreateCircle(
                doc2D,
                edgeMargin,
                -edgeMargin,
                legRadius);
            _wrapper.CreateCircle(
                doc2D,
                w - edgeMargin,
                -edgeMargin,
                legRadius);
            _wrapper.CreateCircle(
                doc2D,
                edgeMargin,
                -(d - edgeMargin),
                legRadius);
            _wrapper.CreateCircle(
                doc2D,
                w - edgeMargin,
                -(d - edgeMargin),
                legRadius);

            sketchDef.EndEdit();
            _wrapper.ExtrudeReverse(sketchEntity, legHeight);
        }

        /// <summary>
        /// Закрывает текущий созданный документ детали.
        /// </summary>
        public void CloseCurrentDocument()
        {
            _wrapper.CloseDocument();
        }
    }
}
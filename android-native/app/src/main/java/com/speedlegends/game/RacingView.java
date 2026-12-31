package com.speedlegends.game;

import android.content.Context;
import android.opengl.GLSurfaceView;
import android.opengl.GLES20;
import android.opengl.Matrix;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.nio.FloatBuffer;

public class RacingView extends GLSurfaceView {
    public static final int LEFT=0, RIGHT=1, GAS=2, BRAKE=3, NITRO=4;
    private final RaceRenderer renderer;
    public RacingView(Context context) {
        super(context);
        setEGLContextClientVersion(2);
        renderer = new RaceRenderer();
        setRenderer(renderer);
        setRenderMode(GLSurfaceView.RENDERMODE_CONTINUOUSLY);
    }
    public void setControl(int key, float value) { renderer.setControl(key, value); }
    public void clearControls() { renderer.clearControls(); }
    public void setTiltInput(float value) { renderer.tiltInput = Math.max(-1f, Math.min(1f, value)); }
    public void setPaused(boolean paused) { renderer.paused = paused; }
    public void selectCar(int index) { queueEvent(() -> renderer.selectCar(index)); }
    public void nextCamera() { renderer.cameraMode = (renderer.cameraMode + 1) % 3; }
    public void setRaceIndex(int index) { renderer.raceIndex = Math.max(0, Math.min(2, index)); }
    public float getDistance() { return renderer.distance; }
    public float getSpeed() { return renderer.speed; }
    public void resetRun() { queueEvent(() -> { renderer.physics.reset(); renderer.carZ=0; renderer.distance=0; renderer.speed=0; renderer.steer=0; renderer.yaw=0; renderer.tiltInput=0; renderer.last=0; renderer.clearControls(); }); }

    private static class RaceRenderer implements Renderer {
        private final float[] controls = new float[5];
        private final Object controlsLock = new Object();
        void setControl(int key, float value) {
            if (key < 0 || key >= controls.length) return;
            synchronized (controlsLock) { controls[key] = Math.max(0f, Math.min(1f, value)); }
        }
        void clearControls() {
            synchronized (controlsLock) { for (int i=0; i<controls.length; i++) controls[i]=0f; }
        }
        volatile float tiltInput = 0f;
        final float[] projection = new float[16], view = new float[16], model = new float[16], vp = new float[16], mvp = new float[16];
        int program, pos, color, matrix;
        FloatBuffer cube;
        FloatBuffer pyramid;
        volatile float carZ=0, steer=0, speed=0, yaw=0;
        volatile float distance=0;
        final DrivingPhysics physics = new DrivingPhysics();
        CarCatalog.Car selectedCar = CarCatalog.CARS[0];
        volatile boolean paused=true;
        volatile int cameraMode=0;
        volatile int raceIndex=0;
        long last=0;
        final float[] cubeVertices = {
            -1,-1,-1, 1,-1,-1, 1,1,-1, -1,-1,-1, 1,1,-1, -1,1,-1,
            -1,-1,1, 1,1,1, 1,-1,1, -1,-1,1, -1,1,1, 1,1,1,
            -1,-1,-1, -1,1,-1, -1,1,1, -1,-1,-1, -1,1,1, -1,-1,1,
            1,-1,-1, 1,-1,1, 1,1,1, 1,-1,-1, 1,1,1, 1,1,-1,
            -1,1,-1, 1,1,-1, 1,1,1, -1,1,-1, 1,1,1, -1,1,1,
            -1,-1,-1, -1,-1,1, 1,-1,1, -1,-1,-1, 1,-1,1, 1,-1,-1
        };

        @Override public void onSurfaceCreated(javax.microedition.khronos.opengles.GL10 gl, javax.microedition.khronos.egl.EGLConfig cfg) {
            GLES20.glClearColor(0.48f,0.70f,0.88f,1f);
            GLES20.glEnable(GLES20.GL_DEPTH_TEST);
            String vs="attribute vec4 aPos; uniform mat4 uMvp; void main(){ gl_Position=uMvp*aPos; }";
            String fs="precision mediump float; uniform vec4 uColor; void main(){ gl_FragColor=uColor; }";
            program=link(vs,fs);
            pos=GLES20.glGetAttribLocation(program,"aPos");
            color=GLES20.glGetUniformLocation(program,"uColor");
            matrix=GLES20.glGetUniformLocation(program,"uMvp");
            ByteBuffer bb=ByteBuffer.allocateDirect(cubeVertices.length*4).order(ByteOrder.nativeOrder());
            cube=bb.asFloatBuffer(); cube.put(cubeVertices).position(0);
            float[] pyramidVertices = {
                -1,0,-1, 1,0,-1, 0,2,0,
                1,0,-1, 1,0,1, 0,2,0,
                1,0,1, -1,0,1, 0,2,0,
                -1,0,1, -1,0,-1, 0,2,0
            };
            ByteBuffer pb=ByteBuffer.allocateDirect(pyramidVertices.length*4).order(ByteOrder.nativeOrder());
            pyramid=pb.asFloatBuffer(); pyramid.put(pyramidVertices).position(0);
        }
        int link(String v,String f){
            int a=GLES20.glCreateShader(GLES20.GL_VERTEX_SHADER); GLES20.glShaderSource(a,v); GLES20.glCompileShader(a);
            int b=GLES20.glCreateShader(GLES20.GL_FRAGMENT_SHADER); GLES20.glShaderSource(b,f); GLES20.glCompileShader(b);
            int p=GLES20.glCreateProgram(); GLES20.glAttachShader(p,a); GLES20.glAttachShader(p,b); GLES20.glLinkProgram(p); return p;
        }
        @Override public void onSurfaceChanged(javax.microedition.khronos.opengles.GL10 gl,int w,int h){
            GLES20.glViewport(0,0,w,h); Matrix.perspectiveM(projection,0,62f,(float)w/Math.max(1,h),0.1f,180f);
        }
        @Override public void onDrawFrame(javax.microedition.khronos.opengles.GL10 gl){
            long now=System.nanoTime(); float dt=last==0?0.016f:Math.min(0.04f,(now-last)/1e9f); last=now;
            float left, right, gas, brake, nitro;
            synchronized (controlsLock) {
                left=controls[LEFT]; right=controls[RIGHT]; gas=controls[GAS];
                brake=controls[BRAKE]; nitro=controls[NITRO];
            }
            if(!paused){
                float touchSteer=(right-left);
                float target=Math.abs(touchSteer)>0.05f?touchSteer:tiltInput;
                physics.update(dt,target,gas,brake,nitro>0,selectedCar);
                steer=physics.steering;
                speed=physics.speedKmh;
                yaw=physics.heading;
                carZ += speed*dt*0.035f;
                distance=carZ;
            } else { speed*=0.94f; }
            if(raceIndex==0) GLES20.glClearColor(0.48f,0.70f,0.88f,1f);
            else if(raceIndex==1) GLES20.glClearColor(0.34f,0.48f,0.62f,1f);
            else GLES20.glClearColor(0.22f,0.30f,0.40f,1f);
            GLES20.glClear(GLES20.GL_COLOR_BUFFER_BIT|GLES20.GL_DEPTH_BUFFER_BIT);
            GLES20.glUseProgram(program);
            float camX=cameraMode==0?(float)Math.sin(yaw)*4f:(cameraMode==1?(float)Math.sin(yaw)*1.5f:physics.lateralPosition);
            float camY=cameraMode==0?5.2f:(cameraMode==1?2.3f:1.15f);
            float camZ=cameraMode==0?carZ-9f:(cameraMode==1?carZ-4.2f:carZ-0.8f);
            float lookY=cameraMode==2?0.85f:0.4f;
            float lookZ=cameraMode==2?carZ+18f:carZ+7f;
            Matrix.setLookAtM(view,0,camX,camY,camZ,(float)Math.sin(yaw)*2f,lookY,lookZ,0,1,0);
            Matrix.multiplyMM(vp,0,projection,0,view,0);
            draw(0,-1.15f,carZ+8,90,0.15f,90,0.18f,0.43f,0.20f,1); // terrain
            for(int i=-1;i<15;i++){
                float z=carZ+(i*8);
                float bend=(float)Math.sin((z+carZ)*(raceIndex==0?0.018f:(raceIndex==1?0.026f:0.034f)))*(raceIndex==0?2.1f:(raceIndex==1?2.8f:3.4f));
                float roadX=bend;
                draw(roadX,-0.22f,z,7.0f,0.18f,4.2f,0.20f,0.21f,0.24f,1);
                draw(roadX-3.45f,-0.08f,z,0.10f,0.04f,4.2f,0.92f,0.92f,0.84f,1);
                draw(roadX+3.45f,-0.08f,z,0.10f,0.04f,4.2f,0.92f,0.92f,0.84f,1);
                if(i%2==0) draw(roadX,-0.015f,z,0.075f,0.025f,1.25f,0.92f,0.90f,0.72f,1);
                draw(roadX-4.0f,-0.12f,z,0.42f,0.08f,4.2f,0.34f,0.30f,0.25f,1);
                draw(roadX+4.0f,-0.12f,z,0.42f,0.08f,4.2f,0.34f,0.30f,0.25f,1);
                if(i%3==0){
                    drawPyramid(roadX-10f,0.0f,z+3,6.5f,7.0f,6.0f,0.28f,0.36f,0.32f);
                    drawPyramid(roadX+10f,0.0f,z+4,7.0f,8.0f,6.5f,0.32f,0.40f,0.35f);
                    drawPyramid(roadX-16f,0.0f,z+5,8.5f,10.0f,8.0f,0.36f,0.42f,0.40f);
                    drawPyramid(roadX+17f,0.0f,z+6,9.0f,11.0f,8.5f,0.34f,0.40f,0.38f);
                }
                if(i%4==0){
                    draw(roadX-6.5f,0.7f,z+2,0.22f,0.8f,0.22f,0.28f,0.18f,0.10f,1);
                    drawPyramid(roadX-6.5f,1.1f,z+2,1.15f,2.5f,1.15f,0.08f,0.30f,0.13f);
                    draw(roadX+6.5f,0.7f,z+3,0.22f,0.8f,0.22f,0.28f,0.18f,0.10f,1);
                    drawPyramid(roadX+6.5f,1.1f,z+3,1.15f,2.5f,1.15f,0.07f,0.28f,0.12f);
                }
            }
            float cx=physics.lateralPosition;
            float carR=((selectedCar.color>>16)&255)/255f;
            float carG=((selectedCar.color>>8)&255)/255f;
            float carB=(selectedCar.color&255)/255f;
            // Layered low-poly sports-car body: chassis, hood, cabin, bumpers and lights.
            draw(cx,0.50f,carZ,1.12f,0.34f,2.08f,carR,carG,carB,1);
            draw(cx,0.69f,carZ+1.15f,0.98f,0.20f,0.82f,carR*0.88f,carG*0.88f,carB*0.88f,1);
            draw(cx,0.91f,carZ-0.02f,0.66f,0.28f,0.88f,0.08f,0.16f,0.23f,1);
            draw(cx,0.34f,carZ+2.02f,1.08f,0.12f,0.16f,0.10f,0.11f,0.13f,1);
            draw(cx,0.34f,carZ-2.02f,1.08f,0.12f,0.16f,0.10f,0.11f,0.13f,1);
            draw(cx-0.78f,0.56f,carZ+1.35f,0.18f,0.08f,0.28f,0.95f,0.88f,0.55f,1);
            draw(cx+0.78f,0.56f,carZ+1.35f,0.18f,0.08f,0.28f,0.95f,0.88f,0.55f,1);
            draw(cx-0.78f,0.53f,carZ-1.65f,0.18f,0.09f,0.24f,0.92f,0.05f,0.03f,1);
            draw(cx+0.78f,0.53f,carZ-1.65f,0.18f,0.09f,0.24f,0.92f,0.05f,0.03f,1);
            if(!paused && nitro>0 && physics.isNitroActive(true)) {
                draw(cx-0.42f,0.42f,carZ-1.65f,0.16f,0.13f,0.72f,1.0f,0.42f,0.05f,1);
                draw(cx+0.42f,0.42f,carZ-1.65f,0.16f,0.13f,0.72f,1.0f,0.42f,0.05f,1);
            }
            for(int side=-1;side<=1;side+=2) for(int front=-1;front<=1;front+=2)
                draw(cx+side*0.94f,0.32f,carZ+front*1.25f,0.20f,0.34f,0.46f,0.025f,0.025f,0.03f,1);
        }
        void selectCar(int index) { if(index>=0 && index<CarCatalog.CARS.length) selectedCar=CarCatalog.CARS[index]; }
        void drawPyramid(float x,float y,float z,float sx,float sy,float sz,float r,float g,float b){
            Matrix.setIdentityM(model,0);
            Matrix.translateM(model,0,x,y,z);
            Matrix.scaleM(model,0,sx,sy,sz);
            Matrix.multiplyMM(mvp,0,vp,0,model,0);
            GLES20.glUniformMatrix4fv(matrix,1,false,mvp,0);
            GLES20.glUniform4f(color,r,g,b,1f);
            pyramid.position(0);
            GLES20.glEnableVertexAttribArray(pos);
            GLES20.glVertexAttribPointer(pos,3,GLES20.GL_FLOAT,false,0,pyramid);
            GLES20.glDrawArrays(GLES20.GL_TRIANGLES,0,12);
            GLES20.glDisableVertexAttribArray(pos);
        }
        void draw(float x,float y,float z,float sx,float sy,float sz,float r,float g,float b,float a){
            Matrix.setIdentityM(model,0); Matrix.translateM(model,0,x,y,z); Matrix.scaleM(model,0,sx,sy,sz);
            Matrix.multiplyMM(mvp,0,vp,0,model,0);
            GLES20.glUniformMatrix4fv(matrix,1,false,mvp,0); GLES20.glUniform4f(color,r,g,b,a);
            cube.position(0); GLES20.glEnableVertexAttribArray(pos);
            GLES20.glVertexAttribPointer(pos,3,GLES20.GL_FLOAT,false,0,cube);
            GLES20.glDrawArrays(GLES20.GL_TRIANGLES,0,36); GLES20.glDisableVertexAttribArray(pos);
        }
    }
}

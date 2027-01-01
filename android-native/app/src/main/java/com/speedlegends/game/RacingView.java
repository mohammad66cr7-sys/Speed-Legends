package com.speedlegends.game;

import android.content.Context;
import android.opengl.GLSurfaceView;
import android.opengl.GLES20;
import android.opengl.Matrix;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.nio.FloatBuffer;

/** Lightweight OpenGL ES 2.0 mountain racer renderer, tuned for Android phones. */
public class RacingView extends GLSurfaceView {
    public static final int LEFT=0, RIGHT=1, GAS=2, BRAKE=3, NITRO=4, REVERSE=5;
    private final RaceRenderer renderer;
    public RacingView(Context context) {
        super(context);
        setEGLContextClientVersion(2);
        setPreserveEGLContextOnPause(true);
        renderer = new RaceRenderer();
        setRenderer(renderer);
        setRenderMode(GLSurfaceView.RENDERMODE_CONTINUOUSLY);
    }
    public void setControl(int key,float value){renderer.setControl(key,value);}
    public void clearControls(){renderer.clearControls();}
    public void setTiltInput(float value){renderer.tiltInput=Math.max(-1f,Math.min(1f,value));}
    public void setPaused(boolean paused){renderer.paused=paused;}
    public void selectCar(int index){queueEvent(()->renderer.selectCar(index));}
    public void nextCamera(){renderer.cameraMode=(renderer.cameraMode+1)%3;}
    public void setRaceIndex(int index){renderer.raceIndex=Math.max(0,Math.min(2,index));}
    public float getDistance(){return renderer.distance;}
    public float getSpeed(){return renderer.speed;}
    public float getNitroRemaining(){return renderer.physics.nitroRemaining();}
    public void resetRun(){queueEvent(()->{renderer.physics.reset();renderer.carZ=0;renderer.distance=0;renderer.speed=0;renderer.steer=0;renderer.yaw=0;renderer.tiltInput=0;renderer.last=0;renderer.clearControls();});}

    private static final class RaceRenderer implements Renderer {
        private final float[] controls=new float[6];
        private final Object controlsLock=new Object();
        void setControl(int key,float value){if(key<0||key>=controls.length)return;synchronized(controlsLock){controls[key]=Math.max(0f,Math.min(1f,value));}}
        void clearControls(){synchronized(controlsLock){for(int i=0;i<controls.length;i++)controls[i]=0f;}}
        volatile float tiltInput=0;
        final float[] projection=new float[16],view=new float[16],model=new float[16],vp=new float[16],mvp=new float[16];
        int program,pos,color,matrix,modelMatrix,cameraUniform,fogColor;
        FloatBuffer cube,pyramid;
        volatile float carZ=0,steer=0,speed=0,yaw=0,distance=0;
        final DrivingPhysics physics=new DrivingPhysics();
        CarCatalog.Car selectedCar=CarCatalog.CARS[0];
        int selectedCarIndex=0;
        volatile boolean paused=true;
        volatile int cameraMode=0,raceIndex=0;
        long last=0;
        final float[] cubeVertices={
            -1,-1,-1,1,-1,-1,1,1,-1,-1,-1,-1,1,1,-1,-1,1,-1,
            -1,-1,1,1,1,1,1,-1,1,-1,-1,1,-1,1,1,1,1,1,
            -1,-1,-1,-1,1,-1,-1,1,1,-1,-1,-1,-1,1,1,-1,-1,1,
            1,-1,-1,1,-1,1,1,1,1,1,-1,-1,1,1,1,1,1,-1,
            -1,1,-1,1,1,-1,1,1,1,-1,1,-1,1,1,1,-1,1,1,
            -1,-1,-1,-1,-1,1,1,-1,1,-1,-1,-1,1,-1,1,1,-1,-1
        };
        @Override public void onSurfaceCreated(javax.microedition.khronos.opengles.GL10 gl,javax.microedition.khronos.egl.EGLConfig cfg){
            GLES20.glClearColor(0.53f,0.72f,0.88f,1f);
            GLES20.glEnable(GLES20.GL_DEPTH_TEST);
            GLES20.glDisable(GLES20.GL_CULL_FACE);
            String vs="attribute vec4 aPos; uniform mat4 uMvp; uniform mat4 uModel; uniform vec3 uCamera; varying float vFog; varying float vHeight; void main(){ vec4 world=uModel*aPos; gl_Position=uMvp*aPos; vFog=clamp((distance(world.xyz,uCamera)-28.0)/105.0,0.0,0.82); vHeight=world.y; }";
            String fs="precision mediump float; uniform vec4 uColor; uniform vec3 uFogColor; varying float vFog; varying float vHeight; void main(){ float heightLight=clamp(vHeight*0.10+0.52,0.0,1.0); float light=0.84+0.16*heightLight; vec3 warmTint=vec3(1.02,0.99,0.94); vec3 base=uColor.rgb*light*warmTint; float haze=smoothstep(0.05,0.82,vFog); vec3 atmospheric=mix(uFogColor,vec3(0.68,0.76,0.79),0.28); gl_FragColor=vec4(mix(base,atmospheric,haze),uColor.a); }";
            program=link(vs,fs);
            pos=GLES20.glGetAttribLocation(program,"aPos");
            color=GLES20.glGetUniformLocation(program,"uColor");
            matrix=GLES20.glGetUniformLocation(program,"uMvp");
            modelMatrix=GLES20.glGetUniformLocation(program,"uModel");
            cameraUniform=GLES20.glGetUniformLocation(program,"uCamera");
            fogColor=GLES20.glGetUniformLocation(program,"uFogColor");
            ByteBuffer bb=ByteBuffer.allocateDirect(cubeVertices.length*4).order(ByteOrder.nativeOrder());
            cube=bb.asFloatBuffer();cube.put(cubeVertices).position(0);
            float[] pv={-1,0,-1,1,0,-1,0,2,0,1,0,-1,1,0,1,0,2,0,1,0,1,-1,0,1,0,2,0,-1,0,1,-1,0,-1,0,2,0};
            ByteBuffer pb=ByteBuffer.allocateDirect(pv.length*4).order(ByteOrder.nativeOrder());
            pyramid=pb.asFloatBuffer();pyramid.put(pv).position(0);
        }
        int link(String v,String f){
            int a=GLES20.glCreateShader(GLES20.GL_VERTEX_SHADER);GLES20.glShaderSource(a,v);GLES20.glCompileShader(a);
            int b=GLES20.glCreateShader(GLES20.GL_FRAGMENT_SHADER);GLES20.glShaderSource(b,f);GLES20.glCompileShader(b);
            int p=GLES20.glCreateProgram();GLES20.glAttachShader(p,a);GLES20.glAttachShader(p,b);GLES20.glLinkProgram(p);return p;
        }
        @Override public void onSurfaceChanged(javax.microedition.khronos.opengles.GL10 gl,int w,int h){
            GLES20.glViewport(0,0,w,h);Matrix.perspectiveM(projection,0,62f,(float)w/Math.max(1,h),0.1f,220f);
        }
        @Override public void onDrawFrame(javax.microedition.khronos.opengles.GL10 gl){
            long now=System.nanoTime();float dt=last==0?0.016f:Math.min(0.04f,(now-last)/1e9f);last=now;
            float left,right,gas,brake,nitro;
            synchronized(controlsLock){left=controls[LEFT];right=controls[RIGHT];gas=controls[GAS];brake=controls[BRAKE];nitro=controls[NITRO];}
            if(!paused){
                float input=right-left;float target=Math.abs(input)>0.05f?input:tiltInput;
                float reverse; synchronized(controlsLock){reverse=controls[REVERSE];}
                physics.update(dt,target,gas,brake,reverse,nitro>0,selectedCar);
                steer=physics.steering;speed=physics.speedKmh;yaw=physics.heading;
                carZ+=speed*dt*0.035f;distance=Math.max(0,carZ);
            }else speed*=0.94f;
            // Distinct atmosphere for each event: alpine morning, warm city dusk, cold highland evening.
            float skyR=raceIndex==0?0.40f:(raceIndex==1?0.48f:0.13f);
            float skyG=raceIndex==0?0.63f:(raceIndex==1?0.34f:0.20f);
            float skyB=raceIndex==0?0.82f:(raceIndex==1?0.48f:0.34f);
            GLES20.glClearColor(skyR,skyG,skyB,1f);
            GLES20.glClear(GLES20.GL_COLOR_BUFFER_BIT|GLES20.GL_DEPTH_BUFFER_BIT);
            GLES20.glUseProgram(program);
            float camX=cameraMode==0?(float)Math.sin(yaw)*4f:(cameraMode==1?(float)Math.sin(yaw)*1.5f:physics.lateralPosition);
            float camY=cameraMode==0?5.2f:(cameraMode==1?2.5f:1.2f);
            float camZ=cameraMode==0?carZ-10f:(cameraMode==1?carZ-4.8f:carZ-0.9f);
            float lookY=cameraMode==2?0.9f:0.6f;
            float lookZ=cameraMode==2?carZ+20f:carZ+12f;
            Matrix.setLookAtM(view,0,camX,camY,camZ,(float)Math.sin(yaw)*2.0f,lookY,lookZ,0,1,0);
            Matrix.multiplyMM(vp,0,projection,0,view,0);
            setSceneUniforms(camX,camY,camZ);
            draw(0,-1.25f,carZ+8,105,0.18f,125,0.20f,0.34f,0.20f,1);
            draw(0,-0.90f,carZ+8,72,0.10f,110,0.25f,0.39f,0.22f,1);
            // Layered mountain silhouettes give the route depth without expensive assets.
            for(int i=0;i<7;i++){
                float z=carZ+42+i*22;
                float x=(i%2==0?-1:1)*(19+(i%3)*7);
                drawPyramid(x,-0.1f,z,15+(i%3)*4,17+(i%4)*5,19,0.30f,0.37f,0.39f);
                drawPyramid(x+(i%2==0?8:-8),-0.1f,z+8,10,12+(i%3)*3,13,0.38f,0.44f,0.44f);
                drawPyramid(x,-0.05f,z-1,7,5,10,0.68f,0.72f,0.70f);
                // Snow caps are reserved for the cold highland event.
                if(raceIndex==2){
                    drawPyramid(x,-0.1f+17+(i%4)*5*0.72f,z,5.2f+(i%2),3.8f,6.2f,0.78f,0.84f,0.88f);
                    drawPyramid(x+(i%2==0?8:-8),-0.1f+12+(i%3)*3*0.72f,z+8,3.5f,2.8f,4.0f,0.83f,0.88f,0.91f);
                }
            }
            int route=raceIndex;
            for(int i=-2;i<15;i++){
                float z=carZ+i*8f;
                float bend=(float)Math.sin((z+carZ)*(route==0?0.018f:(route==1?0.026f:0.034f)))*(route==0?2.0f:(route==1?2.8f:3.4f));
                float roadX=bend;
                // Broad terrain shoulders make the road sit inside a landscape rather than float.
                float groundR=route==0?0.20f:(route==1?0.24f:0.16f);
                float groundG=route==0?0.31f:(route==1?0.25f:0.20f);
                float groundB=route==0?0.19f:(route==1?0.20f:0.22f);
                draw(roadX-13.0f,-0.34f,z,8.4f,0.22f,4.5f,groundR,groundG,groundB,1);
                draw(roadX+13.0f,-0.34f,z,8.4f,0.22f,4.5f,groundR,groundG,groundB,1);
                draw(roadX,-0.20f,z,7.2f,0.18f,4.25f,0.105f,0.12f,0.15f,1);
                draw(roadX,-0.015f,z,6.85f,0.025f,4.0f,0.19f,0.20f,0.22f,1);
                draw(roadX-3.52f,-0.01f,z,0.10f,0.045f,4.2f,0.92f,0.87f,0.68f,1);
                draw(roadX+3.52f,-0.01f,z,0.10f,0.045f,4.2f,0.92f,0.87f,0.68f,1);
                draw(roadX-4.05f,-0.08f,z,0.42f,0.12f,4.2f,0.32f,0.28f,0.22f,1);
                // Route-specific roadside lighting and reflective markers.
                if(route==0 && i%3==0){
                    draw(roadX-4.55f,1.55f,z,0.055f,1.55f,0.055f,0.22f,0.25f,0.22f,1);
                    draw(roadX-4.55f,3.08f,z,0.34f,0.07f,0.34f,0.92f,0.88f,0.66f,1);
                }else if(route==1 && i%2==0){
                    draw(roadX-4.55f,0.22f,z,0.07f,0.24f,0.07f,0.15f,0.16f,0.18f,1);
                    draw(roadX-4.55f,0.48f,z,0.16f,0.12f,0.16f,0.98f,0.70f,0.32f,1);
                }else if(route==2 && i%3==0){
                    draw(roadX+4.55f,0.62f,z,0.10f,0.62f,0.10f,0.62f,0.70f,0.78f,1);
                    draw(roadX+4.55f,1.25f,z,0.20f,0.09f,0.20f,0.70f,0.84f,1.0f,1);
                }
                draw(roadX+4.05f,-0.08f,z,0.42f,0.12f,4.2f,0.32f,0.28f,0.22f,1);
                // Bright edge paint and alternating shoulder rumble strips.
                draw(roadX-3.39f,0.012f,z,0.035f,0.018f,4.0f,0.96f,0.91f,0.72f,1);
                draw(roadX+3.39f,0.012f,z,0.035f,0.018f,4.0f,0.96f,0.91f,0.72f,1);
                if(i%2==0){
                    draw(roadX-3.18f,0.018f,z,0.20f,0.022f,0.62f,0.78f,0.18f,0.12f,1);
                    draw(roadX+3.18f,0.018f,z,0.20f,0.022f,0.62f,0.78f,0.18f,0.12f,1);
                    draw(roadX,-0.0f,z,0.075f,0.025f,1.35f,0.94f,0.91f,0.76f,1);
                }
                // Small reflective roadside markers for depth and night visibility.
                if(i%3==0){
                    draw(roadX-4.43f,0.30f,z,0.055f,0.12f,0.055f,0.92f,0.78f,0.42f,1);
                    draw(roadX+4.43f,0.30f,z,0.055f,0.12f,0.055f,0.92f,0.78f,0.42f,1);
                }
                // Metal roadside rails and posts.
                draw(roadX-4.35f,0.38f,z,0.07f,0.055f,4.0f,0.48f,0.52f,0.55f,1);
                draw(roadX+4.35f,0.38f,z,0.07f,0.055f,4.0f,0.48f,0.52f,0.55f,1);
                if(i%2==0){
                    draw(roadX-4.35f,0.13f,z,0.08f,0.28f,0.08f,0.36f,0.38f,0.40f,1);
                    draw(roadX+4.35f,0.13f,z,0.08f,0.28f,0.08f,0.36f,0.38f,0.40f,1);
                }
                // Urban asphalt details: dashed lane separators and sidewalk curbs.
                if(route==1){
                    if(i%2==0){
                        draw(roadX,-0.002f,z,0.045f,0.022f,1.65f,0.92f,0.84f,0.58f,1);
                        draw(roadX-3.72f,0.10f,z,0.18f,0.12f,4.0f,0.38f,0.39f,0.40f,1);
                        draw(roadX+3.72f,0.10f,z,0.18f,0.12f,4.0f,0.38f,0.39f,0.40f,1);
                    }
                    if(i%6==0){
                        for(int stripe=-2;stripe<=2;stripe++){
                            draw(roadX+stripe*0.82f,0.025f,z+2.65f,0.24f,0.025f,0.58f,0.82f,0.84f,0.82f,1);
                        }
                    }
                }
                // Urban stage: compact blocks, lit windows and street lamps.
                if(route==1 && i%2==0){
                    float heightL=5.5f+(i%3)*1.7f;
                    float heightR=6.2f+((i+1)%3)*1.5f;
                    float shade=0.24f+(i%3)*0.045f;
                    draw(roadX-10.2f,heightL*0.5f,z+1.5f,2.0f,heightL*0.5f,3.2f,shade,shade+0.035f,shade+0.07f,1);
                    draw(roadX+10.4f,heightR*0.5f,z-1.0f,2.1f,heightR*0.5f,3.0f,shade+0.045f,shade+0.02f,shade,1);
                    for(int floor=1;floor<3;floor++){
                        float wy=1.0f+floor*1.65f;
                        draw(roadX-10.2f,wy,z+1.5f,1.55f,0.34f,0.035f,0.72f,0.72f,0.62f,1);
                        draw(roadX+10.4f,wy,z-1.0f,1.62f,0.34f,0.035f,0.72f,0.72f,0.62f,1);
                    }
                    draw(roadX-6.1f,2.6f,z+1.5f,0.07f,2.6f,0.07f,0.16f,0.17f,0.18f,1);
                    draw(roadX-6.1f,5.2f,z+1.5f,0.42f,0.08f,0.42f,0.95f,0.78f,0.42f,1);
                    draw(roadX+6.1f,2.6f,z-1.0f,0.07f,2.6f,0.07f,0.16f,0.17f,0.18f,1);
                    draw(roadX+6.1f,5.2f,z-1.0f,0.42f,0.08f,0.42f,0.95f,0.78f,0.42f,1);
                }
                // Route identity: urban direction boards and snowbanks on the alpine course.
                if(route==1 && i%4==0){
                    draw(roadX-7.0f,1.65f,z+1.0f,0.07f,1.55f,0.07f,0.18f,0.19f,0.20f,1);
                    draw(roadX-7.0f,3.05f,z+1.0f,1.05f,0.48f,0.12f,0.08f,0.28f,0.22f,1);
                    draw(roadX-7.0f,3.05f,z+1.13f,0.78f,0.035f,0.025f,0.88f,0.91f,0.78f,1);
                    draw(roadX+7.2f,1.45f,z-1.0f,0.07f,1.35f,0.07f,0.18f,0.19f,0.20f,1);
                    draw(roadX+7.2f,2.68f,z-1.0f,0.92f,0.42f,0.12f,0.10f,0.25f,0.34f,1);
                }else if(route==2 && i%2==0){
                    draw(roadX-5.15f,0.12f,z+1.5f,0.55f,0.18f,1.9f,0.72f,0.80f,0.86f,1);
                    draw(roadX+5.15f,0.12f,z-1.0f,0.55f,0.18f,1.9f,0.72f,0.80f,0.86f,1);
                    draw(roadX-5.15f,0.29f,z+1.5f,0.42f,0.045f,1.5f,0.88f,0.91f,0.94f,1);
                    draw(roadX+5.15f,0.29f,z-1.0f,0.42f,0.045f,1.5f,0.88f,0.91f,0.94f,1);
                }
                // Rock shelves and scattered boulders vary between the mountain stages.
                if(route!=1 && i%4==0){
                    float rockR=route==2?0.30f:0.36f;
                    float rockG=route==2?0.33f:0.35f;
                    float rockB=route==2?0.39f:0.32f;
                    draw(roadX-8.0f,0.10f,z+2.0f,1.05f,0.62f,1.55f,rockR,rockG,rockB,1);
                    draw(roadX+8.7f,0.12f,z-1.0f,1.25f,0.72f,1.35f,rockR*0.92f,rockG*0.94f,rockB,1);
                    if(route==2){
                        draw(roadX-8.0f,0.69f,z+2.0f,0.72f,0.12f,1.02f,0.72f,0.78f,0.82f,1);
                        draw(roadX+8.7f,0.80f,z-1.0f,0.82f,0.12f,0.90f,0.72f,0.78f,0.82f,1);
                    }
                }
                // Dense evergreen forest, alternating distance and scale.
                if(i%2==0){
                    tree(roadX-6.8f,z+1,1.0f+(i%3)*0.12f);
                    tree(roadX+7.0f,z+3,1.1f+(i%2)*0.16f);
                    if(i%4==0){
                        tree(roadX-10.5f,z+5,1.35f);
                        tree(roadX+11.2f,z+1,1.45f);
                        draw(roadX-8.9f,-0.02f,z+2,0.55f,0.34f,0.48f,0.34f,0.32f,0.29f,1);
                        draw(roadX+9.4f,-0.02f,z+4,0.72f,0.42f,0.58f,0.38f,0.35f,0.31f,1);
                    }
                    if(i%3==0){tree(roadX-14f,z+7,1.7f);tree(roadX+15f,z+8,1.65f);}
                }
            }
            drawPlayerCar(nitro);
        }
        void setSceneUniforms(float x,float y,float z){GLES20.glUniform3f(cameraUniform,x,y,z);GLES20.glUniform3f(fogColor,0.55f,0.68f,0.72f);}
        void tree(float x,float z,float s){
            draw(x,0.52f,z,0.16f,0.65f,0.16f,0.25f,0.15f,0.09f,1);
            drawPyramid(x,0.45f,z,s*0.95f,s*2.0f,s*0.95f,0.045f,0.22f,0.10f);
            drawPyramid(x,1.25f*s,z,s*0.68f,s*1.55f,s*0.68f,0.055f,0.30f,0.13f);
            drawPyramid(x,1.95f*s,z,s*0.40f,s*1.05f,s*0.40f,0.08f,0.37f,0.16f);
        }
        void drawPlayerCar(float nitro){
            float cx=physics.lateralPosition;
            float r=((selectedCar.color>>16)&255)/255f,g=((selectedCar.color>>8)&255)/255f,b=(selectedCar.color&255)/255f;
            // Five distinct body silhouettes, reused across ten tuned car variants.
            int style=selectedCarIndex%5;
            float bodyW=style==0?1.10f:(style==1?1.18f:(style==2?1.02f:(style==3?1.14f:1.06f)));
            float bodyH=style==2?0.34f:(style==4?0.27f:0.30f);
            float bodyL=style==1?2.24f:(style==3?1.96f:2.10f);
            float roofW=style==1?0.72f:(style==2?0.59f:0.66f);
            float roofH=style==2?0.23f:(style==4?0.34f:0.28f);
            float roofZ=style==3?-0.18f:(style==4?0.10f:-0.05f);
            // Layered body, hood and cabin proportions create coupe, GT, muscle and supercar profiles.
            draw(cx,0.48f,carZ,bodyW,bodyH,bodyL,r*0.88f,g*0.88f,b*0.88f,1);
            draw(cx,0.64f,carZ+1.36f,bodyW*0.89f,0.16f,style==3?0.62f:0.72f,r,g,b,1);
            draw(cx,0.68f,carZ+1.10f,bodyW*0.83f,0.20f,0.82f,r*0.92f,g*0.92f,b*0.92f,1);
            draw(cx,0.86f+roofH-0.28f,carZ+roofZ,roofW,roofH,style==1?1.02f:0.90f,0.035f,0.075f,0.105f,1);
            draw(cx,0.96f+roofH-0.28f,carZ+roofZ-0.03f,roofW*0.80f,0.06f,0.72f,0.20f,0.29f,0.34f,1);
            // Windscreen, rear glass and side windows.
            draw(cx,0.91f,carZ+0.68f,0.76f,0.16f,0.10f,0.045f,0.095f,0.13f,1);
            draw(cx,0.91f,carZ-0.72f,0.72f,0.14f,0.10f,0.035f,0.075f,0.105f,1);
            for(int side=-1;side<=1;side+=2){
                draw(cx+side*0.91f,0.83f,carZ+0.28f,0.045f,0.16f,0.43f,0.055f,0.12f,0.16f,1);
                draw(cx+side*0.91f,0.82f,carZ-0.38f,0.045f,0.15f,0.32f,0.035f,0.085f,0.12f,1);
                draw(cx+side*1.02f,0.72f,carZ+0.48f,0.18f,0.07f,0.20f,r*0.8f,g*0.8f,b*0.8f,1);
            }
            // Sport rear wing, splitter and subtle body trim.
            draw(cx,style==2?0.86f:0.78f,carZ-1.78f,style==3?0.78f:1.02f,style==4?0.11f:0.07f,0.16f,0.08f,0.09f,0.11f,1);
            draw(cx-0.72f,0.67f,carZ-1.78f,0.06f,0.18f,0.07f,0.12f,0.13f,0.15f,1);
            draw(cx+0.72f,0.67f,carZ-1.78f,0.06f,0.18f,0.07f,0.12f,0.13f,0.15f,1);
            draw(cx,0.43f,carZ+1.86f,0.72f,0.045f,0.18f,0.16f,0.17f,0.18f,1);
            draw(cx,0.34f,carZ+2.02f,1.08f,0.12f,0.17f,0.08f,0.09f,0.11f,1);
            draw(cx,0.34f,carZ-2.02f,1.08f,0.12f,0.17f,0.10f,0.10f,0.12f,1);
            // Four tyres with visible alloy hubs and brake-disc accents.
            for(int side=-1;side<=1;side+=2)for(int front=-1;front<=1;front+=2){
                float wx=cx+side*(bodyW*0.86f);
                float wz=carZ+front*(bodyL*0.59f);
                draw(wx,0.31f,wz,0.20f,0.34f,0.46f,0.018f,0.020f,0.024f,1);
                draw(wx+side*0.205f,0.31f,wz,0.035f,0.19f,0.22f,0.48f,0.52f,0.56f,1);
                draw(wx+side*0.235f,0.31f,wz,0.025f,0.10f,0.12f,0.12f,0.15f,0.18f,1);
                draw(cx+side*(bodyW*0.72f),0.55f,carZ+1.62f,0.16f,0.07f,0.22f,0.96f,0.88f,0.62f,1);
            }
            // Side skirts, front grille and hood accents vary with the selected class.
            for(int side=-1;side<=1;side+=2){
                draw(cx+side*(bodyW*0.91f),0.35f,carZ,0.075f,0.12f,1.38f,0.075f,0.085f,0.095f,1);
                draw(cx+side*0.34f,0.48f,carZ+1.93f,0.20f,0.055f,0.035f,0.055f,0.065f,0.075f,1);
                if(style==1||style==3){
                    draw(cx+side*0.52f,0.72f,carZ+0.92f,0.22f,0.025f,0.30f,0.10f,0.12f,0.14f,1);
                }
            }
            draw(cx,0.39f,carZ+2.04f,0.40f,0.10f,0.045f,0.025f,0.030f,0.035f,1);
            if(style==0||style==2){
                draw(cx,0.655f,carZ+0.30f,0.055f,0.018f,0.68f,Math.min(1f,r*1.2f),Math.min(1f,g*1.2f),Math.min(1f,b*1.2f),1);
            }
            // Racing livery: paired shoulder stripes and a contrasting roof panel.
            float stripeR=style==0?0.92f:(style==1?0.88f:(style==2?0.12f:(style==3?0.92f:0.16f)));
            float stripeG=style==0?0.92f:(style==1?0.28f:(style==2?0.78f:(style==3?0.76f:0.82f)));
            float stripeB=style==0?0.96f:(style==1?0.12f:(style==2?0.96f:(style==3?0.18f:0.92f)));
            for(int side=-1;side<=1;side+=2){
                draw(cx+side*0.72f,0.655f,carZ+1.42f,0.055f,0.018f,0.43f,stripeR,stripeG,stripeB,1);
                draw(cx+side*0.78f,0.655f,carZ-1.28f,0.045f,0.018f,0.38f,stripeR,stripeG,stripeB,1);
                draw(cx+side*1.015f,0.49f,carZ-0.02f,0.025f,0.035f,0.62f,0.62f,0.66f,0.70f,1);
            }
            draw(cx,0.86f+roofH-0.28f,carZ+roofZ,roofW*0.13f,roofH*0.94f,0.78f,stripeR,stripeG,stripeB,1);
            // Class-specific signature details: vents, intakes and roof aero.
            if(style==0){
                for(int side=-1;side<=1;side+=2){
                    draw(cx+side*0.72f,0.665f,carZ+0.35f,0.16f,0.025f,0.34f,0.035f,0.045f,0.055f,1);
                    draw(cx+side*0.98f,0.60f,carZ-0.35f,0.035f,0.10f,0.38f,0.10f,0.12f,0.14f,1);
                }
            }else if(style==1){
                draw(cx,1.12f,carZ-0.02f,0.20f,0.10f,0.34f,0.075f,0.085f,0.095f,1);
                for(int side=-1;side<=1;side+=2)
                    draw(cx+side*0.82f,0.62f,carZ-0.55f,0.13f,0.045f,0.42f,0.055f,0.065f,0.075f,1);
            }else if(style==2){
                for(int side=-1;side<=1;side+=2){
                    draw(cx+side*0.70f,0.68f,carZ+0.42f,0.12f,0.025f,0.48f,0.025f,0.035f,0.045f,1);
                    draw(cx+side*1.02f,0.54f,carZ-0.48f,0.035f,0.12f,0.48f,0.12f,0.13f,0.15f,1);
                }
            }else if(style==3){
                draw(cx,0.70f,carZ+0.18f,0.11f,0.025f,0.55f,0.035f,0.045f,0.055f,1);
                for(int side=-1;side<=1;side+=2)
                    draw(cx+side*0.90f,0.59f,carZ-0.42f,0.035f,0.11f,0.50f,0.09f,0.10f,0.12f,1);
            }else{
                draw(cx,1.12f,carZ+0.02f,0.25f,0.09f,0.40f,0.07f,0.08f,0.09f,1);
                draw(cx,0.69f,carZ+0.58f,0.32f,0.025f,0.22f,0.025f,0.035f,0.045f,1);
                for(int side=-1;side<=1;side+=2)
                    draw(cx+side*0.95f,0.57f,carZ-0.38f,0.035f,0.13f,0.52f,0.10f,0.11f,0.13f,1);
            }
            draw(cx-0.78f,0.53f,carZ-1.65f,0.16f,0.08f,0.24f,0.95f,0.04f,0.025f,1);
            draw(cx+0.78f,0.53f,carZ-1.65f,0.16f,0.08f,0.24f,0.95f,0.04f,0.025f,1);
            draw(cx-0.78f,0.50f,carZ+1.92f,0.19f,0.07f,0.10f,0.96f,0.91f,0.70f,1);
            draw(cx+0.78f,0.50f,carZ+1.92f,0.19f,0.07f,0.10f,0.96f,0.91f,0.70f,1);
            if(!paused&&nitro>0&&physics.isNitroActive(true)){
                // Compact layered exhaust glow: vivid core with a cyan outer plume.
                float pulse=0.88f+(float)Math.sin(System.nanoTime()*0.000000018)*0.12f;
                for(int side=-1;side<=1;side+=2){
                    float ex=cx+side*0.40f;
                    draw(ex,0.39f,carZ-1.98f,0.19f,0.15f,0.78f,0.02f,0.48f,0.95f,1);
                    draw(ex,0.39f,carZ-2.20f,0.105f*pulse,0.09f,0.62f,0.10f,0.88f,1.0f,1);
                    draw(ex,0.39f,carZ-2.38f,0.055f*pulse,0.055f,0.42f,0.82f,0.96f,1.0f,1);
                }
            }
        }
        void selectCar(int index){if(index>=0&&index<CarCatalog.CARS.length){selectedCarIndex=index;selectedCar=CarCatalog.CARS[index];}}
        void drawPyramid(float x,float y,float z,float sx,float sy,float sz,float r,float g,float b){
            Matrix.setIdentityM(model,0);Matrix.translateM(model,0,x,y,z);Matrix.scaleM(model,0,sx,sy,sz);
            Matrix.multiplyMM(mvp,0,vp,0,model,0);GLES20.glUniformMatrix4fv(matrix,1,false,mvp,0);GLES20.glUniformMatrix4fv(modelMatrix,1,false,model,0);
            GLES20.glUniform4f(color,r,g,b,1);pyramid.position(0);GLES20.glEnableVertexAttribArray(pos);
            GLES20.glVertexAttribPointer(pos,3,GLES20.GL_FLOAT,false,0,pyramid);GLES20.glDrawArrays(GLES20.GL_TRIANGLES,0,12);GLES20.glDisableVertexAttribArray(pos);
        }
        void draw(float x,float y,float z,float sx,float sy,float sz,float r,float g,float b,float a){
            Matrix.setIdentityM(model,0);Matrix.translateM(model,0,x,y,z);Matrix.scaleM(model,0,sx,sy,sz);
            Matrix.multiplyMM(mvp,0,vp,0,model,0);GLES20.glUniformMatrix4fv(matrix,1,false,mvp,0);GLES20.glUniformMatrix4fv(modelMatrix,1,false,model,0);
            GLES20.glUniform4f(color,r,g,b,a);cube.position(0);GLES20.glEnableVertexAttribArray(pos);
            GLES20.glVertexAttribPointer(pos,3,GLES20.GL_FLOAT,false,0,cube);GLES20.glDrawArrays(GLES20.GL_TRIANGLES,0,36);GLES20.glDisableVertexAttribArray(pos);
        }
    }
}